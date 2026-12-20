// @ClaudeCode: touch here - mock catalog clients backed by MockCatalogStore
using inventory.cars.site.Models.Catalog;
using static inventory.cars.site.Services.Clients.MockCatalogStore;

namespace inventory.cars.site.Services.Clients
{
    public class MockMakeClient(MockCatalogStore store) : IMakeClient
    {
        private const string DuplicateName = "Ya existe una marca con ese nombre.";

        public Task<IReadOnlyList<MakeViewModel>> GetAllAsync(CatalogQuery? query = null)
        {
            query ??= new CatalogQuery();
            lock (store.Sync)
            {
                IReadOnlyList<MakeViewModel> items = store.Makes
                    .Where(make => query.IsActive is null || make.IsActive == query.IsActive)
                    .Where(make => Matches(make.Name, query.Search) || Matches(make.CountryOfOrigin ?? string.Empty, query.Search))
                    .OrderBy(make => make.Name)
                    .Select(ToViewModel)
                    .ToList();
                return Task.FromResult(items);
            }
        }

        public Task<MakeViewModel?> GetByIdAsync(int id)
        {
            lock (store.Sync)
            {
                var make = store.Makes.FirstOrDefault(item => item.Id == id);
                return Task.FromResult(make is null ? null : ToViewModel(make));
            }
        }

        public Task<ClientResult<int>> CreateAsync(MakeFormViewModel form)
        {
            lock (store.Sync)
            {
                if (store.Makes.Any(make => SameName(make.Name, form.Name)))
                {
                    return Task.FromResult(ClientResult<int>.Fail(DuplicateName, nameof(form.Name)));
                }

                var make = new MakeRecord
                {
                    Id = NextId(store.Makes, item => item.Id),
                    Name = form.Name.Trim(),
                    CountryOfOrigin = form.CountryOfOrigin?.Trim()
                };
                store.Makes.Add(make);
                return Task.FromResult(ClientResult<int>.Ok(make.Id));
            }
        }

        public Task<ClientResult> UpdateAsync(int id, MakeFormViewModel form)
        {
            lock (store.Sync)
            {
                var make = store.Makes.FirstOrDefault(item => item.Id == id);
                if (make is null)
                {
                    return Task.FromResult(ClientResult.Fail("La marca no existe."));
                }

                if (store.Makes.Any(item => item.Id != id && SameName(item.Name, form.Name)))
                {
                    return Task.FromResult(ClientResult.Fail(DuplicateName, nameof(form.Name)));
                }

                make.Name = form.Name.Trim();
                make.CountryOfOrigin = form.CountryOfOrigin?.Trim();
                return Task.FromResult(ClientResult.Ok());
            }
        }

        public Task<ClientResult> SetActiveAsync(int id, bool isActive)
        {
            lock (store.Sync)
            {
                var make = store.Makes.FirstOrDefault(item => item.Id == id);
                if (make is null)
                {
                    return Task.FromResult(ClientResult.Fail("La marca no existe."));
                }

                make.IsActive = isActive;
                return Task.FromResult(ClientResult.Ok());
            }
        }

        private MakeViewModel ToViewModel(MakeRecord make) => new()
        {
            Id = make.Id,
            Name = make.Name,
            CountryOfOrigin = make.CountryOfOrigin,
            IsActive = make.IsActive,
            ModelCount = store.Models.Count(model => model.MakeId == make.Id)
        };
    }

    public class MockCarModelClient(MockCatalogStore store) : ICarModelClient
    {
        private const string DuplicateName = "Esta marca ya tiene un modelo con ese nombre.";

        public Task<IReadOnlyList<CarModelViewModel>> GetAllAsync(CatalogQuery? query = null)
        {
            query ??= new CatalogQuery();
            lock (store.Sync)
            {
                IReadOnlyList<CarModelViewModel> items = store.Models
                    .Where(model => query.IsActive is null || model.IsActive == query.IsActive)
                    .Where(model => query.MakeId is null || model.MakeId == query.MakeId)
                    .Select(ToViewModel)
                    .Where(model => Matches(model.Name, query.Search) || Matches(model.MakeName, query.Search))
                    .OrderBy(model => model.MakeName).ThenBy(model => model.Name)
                    .ToList();
                return Task.FromResult(items);
            }
        }

        public Task<CarModelViewModel?> GetByIdAsync(int id)
        {
            lock (store.Sync)
            {
                var model = store.Models.FirstOrDefault(item => item.Id == id);
                return Task.FromResult(model is null ? null : ToViewModel(model));
            }
        }

        public Task<ClientResult<int>> CreateAsync(CarModelFormViewModel form)
        {
            lock (store.Sync)
            {
                var error = Check(null, form);
                if (error is not null)
                {
                    return Task.FromResult(ClientResult<int>.Fail(error.Error!, error.Field));
                }

                var model = new ModelRecord
                {
                    Id = NextId(store.Models, item => item.Id),
                    MakeId = form.MakeId!.Value,
                    Name = form.Name.Trim(),
                    BodyType = form.BodyType!.Value
                };
                store.Models.Add(model);
                return Task.FromResult(ClientResult<int>.Ok(model.Id));
            }
        }

        public Task<ClientResult> UpdateAsync(int id, CarModelFormViewModel form)
        {
            lock (store.Sync)
            {
                var model = store.Models.FirstOrDefault(item => item.Id == id);
                if (model is null)
                {
                    return Task.FromResult(ClientResult.Fail("El modelo no existe."));
                }

                var error = Check(id, form);
                if (error is not null)
                {
                    return Task.FromResult(error);
                }

                model.MakeId = form.MakeId!.Value;
                model.Name = form.Name.Trim();
                model.BodyType = form.BodyType!.Value;
                return Task.FromResult(ClientResult.Ok());
            }
        }

        public Task<ClientResult> SetActiveAsync(int id, bool isActive)
        {
            lock (store.Sync)
            {
                var model = store.Models.FirstOrDefault(item => item.Id == id);
                if (model is null)
                {
                    return Task.FromResult(ClientResult.Fail("El modelo no existe."));
                }

                model.IsActive = isActive;
                return Task.FromResult(ClientResult.Ok());
            }
        }

        private ClientResult? Check(int? id, CarModelFormViewModel form)
        {
            if (!store.Makes.Any(make => make.Id == form.MakeId))
            {
                return ClientResult.Fail("La marca no existe.", nameof(form.MakeId));
            }

            if (store.Models.Any(item => item.Id != id && item.MakeId == form.MakeId && SameName(item.Name, form.Name)))
            {
                return ClientResult.Fail(DuplicateName, nameof(form.Name));
            }

            return null;
        }

        private CarModelViewModel ToViewModel(ModelRecord model) => new()
        {
            Id = model.Id,
            MakeId = model.MakeId,
            MakeName = store.Makes.FirstOrDefault(make => make.Id == model.MakeId)?.Name ?? "—",
            Name = model.Name,
            BodyType = model.BodyType,
            IsActive = model.IsActive,
            VersionCount = store.Versions.Count(version => version.ModelId == model.Id)
        };
    }

    public class MockCarVersionClient(MockCatalogStore store) : ICarVersionClient
    {
        private const string DuplicateName = "Este modelo ya tiene una versión con ese nombre.";

        public Task<IReadOnlyList<CarVersionViewModel>> GetAllAsync(CatalogQuery? query = null)
        {
            query ??= new CatalogQuery();
            lock (store.Sync)
            {
                IReadOnlyList<CarVersionViewModel> items = store.Versions
                    .Where(version => query.IsActive is null || version.IsActive == query.IsActive)
                    .Where(version => query.ModelId is null || version.ModelId == query.ModelId)
                    .Select(ToViewModel)
                    .Where(version => query.MakeId is null || version.MakeId == query.MakeId)
                    .Where(version => Matches(version.Name, query.Search) || Matches(version.ModelName, query.Search) || Matches(version.MakeName, query.Search))
                    .OrderBy(version => version.MakeName).ThenBy(version => version.ModelName).ThenBy(version => version.Name)
                    .ToList();
                return Task.FromResult(items);
            }
        }

        public Task<CarVersionViewModel?> GetByIdAsync(int id)
        {
            lock (store.Sync)
            {
                var version = store.Versions.FirstOrDefault(item => item.Id == id);
                return Task.FromResult(version is null ? null : ToViewModel(version));
            }
        }

        public Task<ClientResult<int>> CreateAsync(CarVersionFormViewModel form)
        {
            lock (store.Sync)
            {
                var error = Check(null, form);
                if (error is not null)
                {
                    return Task.FromResult(ClientResult<int>.Fail(error.Error!, error.Field));
                }

                var version = new VersionRecord
                {
                    Id = NextId(store.Versions, item => item.Id),
                    ModelId = form.ModelId!.Value,
                    Name = form.Name.Trim(),
                    YearFrom = form.YearFrom!.Value,
                    YearTo = form.YearTo
                };
                store.Versions.Add(version);
                return Task.FromResult(ClientResult<int>.Ok(version.Id));
            }
        }

        public Task<ClientResult> UpdateAsync(int id, CarVersionFormViewModel form)
        {
            lock (store.Sync)
            {
                var version = store.Versions.FirstOrDefault(item => item.Id == id);
                if (version is null)
                {
                    return Task.FromResult(ClientResult.Fail("La versión no existe."));
                }

                var error = Check(id, form);
                if (error is not null)
                {
                    return Task.FromResult(error);
                }

                version.ModelId = form.ModelId!.Value;
                version.Name = form.Name.Trim();
                version.YearFrom = form.YearFrom!.Value;
                version.YearTo = form.YearTo;
                return Task.FromResult(ClientResult.Ok());
            }
        }

        public Task<ClientResult> SetActiveAsync(int id, bool isActive)
        {
            lock (store.Sync)
            {
                var version = store.Versions.FirstOrDefault(item => item.Id == id);
                if (version is null)
                {
                    return Task.FromResult(ClientResult.Fail("La versión no existe."));
                }

                version.IsActive = isActive;
                return Task.FromResult(ClientResult.Ok());
            }
        }

        private ClientResult? Check(int? id, CarVersionFormViewModel form)
        {
            var model = store.Models.FirstOrDefault(item => item.Id == form.ModelId);
            if (model is null || model.MakeId != form.MakeId)
            {
                return ClientResult.Fail("El modelo no existe o no pertenece a la marca.", nameof(form.ModelId));
            }

            if (store.Versions.Any(item => item.Id != id && item.ModelId == form.ModelId && SameName(item.Name, form.Name)))
            {
                return ClientResult.Fail(DuplicateName, nameof(form.Name));
            }

            return null;
        }

        private CarVersionViewModel ToViewModel(VersionRecord version)
        {
            var model = store.Models.FirstOrDefault(item => item.Id == version.ModelId);
            var make = model is null ? null : store.Makes.FirstOrDefault(item => item.Id == model.MakeId);

            return new CarVersionViewModel
            {
                Id = version.Id,
                ModelId = version.ModelId,
                ModelName = model?.Name ?? "—",
                MakeId = make?.Id ?? 0,
                MakeName = make?.Name ?? "—",
                Name = version.Name,
                YearFrom = version.YearFrom,
                YearTo = version.YearTo,
                IsActive = version.IsActive
            };
        }
    }
}
