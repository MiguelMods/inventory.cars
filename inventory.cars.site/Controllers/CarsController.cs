// @ClaudeCode: touch here - car registration (vehicle intake) using make / model / version catalogs
using inventory.cars.site.Models;
using inventory.cars.site.Models.Catalog;
using inventory.cars.site.Services;
using inventory.cars.site.Services.Clients;
using Microsoft.AspNetCore.Mvc;

namespace inventory.cars.site.Controllers
{
    public class CarsController(
        ICarService carService,
        IImageStorageService imageStorage,
        IMakeClient makeClient,
        ICarModelClient carModelClient,
        ICarVersionClient carVersionClient) : Controller
    {
        // 5 sections x 5 images x 5 MB + form fields
        private const long MaxRequestBytes = 130_000_000;

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var carRegister = new CarRegisterViewModel();
            await FillCatalogOptionsAsync(carRegister);
            return View(carRegister);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(MaxRequestBytes)]
        [RequestFormLimits(MultipartBodyLengthLimit = MaxRequestBytes)]
        public async Task<IActionResult> Create(CarRegisterViewModel carRegister)
        {
            var selection = await ResolveSelectionAsync(carRegister);

            if (!ModelState.IsValid || selection is null)
            {
                await FillCatalogOptionsAsync(carRegister);
                return View(carRegister);
            }

            var carId = await carService.AddCarAsync(carRegister, selection);

            var images = new Dictionary<ImageSection, IReadOnlyList<string>>();
            foreach (var (section, files) in carRegister.GetImagesBySection())
            {
                if (files.Count > 0)
                {
                    images[section] = await imageStorage.SaveAsync(carId, section, files);
                }
            }

            await carService.SetImagesAsync(carId, images);

            var fullName = string.Join(" ", new[] { selection.MakeName, selection.ModelName, selection.VersionName, carRegister.Year?.ToString() }.Where(part => !string.IsNullOrEmpty(part)));
            TempData["SuccessMessage"] = $"{fullName} se registró en el inventario.";
            return RedirectToAction("Index", "Home");
        }

        /// <summary>Checks the selected make / model / version are active and belong together; adds ModelState errors otherwise.</summary>
        private async Task<CatalogSelection?> ResolveSelectionAsync(CarRegisterViewModel carRegister)
        {
            if (carRegister.MakeId is null || carRegister.ModelId is null)
            {
                return null;
            }

            var make = await makeClient.GetByIdAsync(carRegister.MakeId.Value);
            if (make is null || !make.IsActive)
            {
                ModelState.AddModelError(nameof(carRegister.MakeId), "Selecciona una marca activa.");
                return null;
            }

            var carModel = await carModelClient.GetByIdAsync(carRegister.ModelId.Value);
            if (carModel is null || !carModel.IsActive || carModel.MakeId != make.Id)
            {
                ModelState.AddModelError(nameof(carRegister.ModelId), "Selecciona un modelo activo de esa marca.");
                return null;
            }

            string? versionName = null;
            if (carRegister.VersionId is not null)
            {
                var version = await carVersionClient.GetByIdAsync(carRegister.VersionId.Value);
                if (version is null || !version.IsActive || version.ModelId != carModel.Id)
                {
                    ModelState.AddModelError(nameof(carRegister.VersionId), "Selecciona una versión activa de ese modelo.");
                    return null;
                }

                if (carRegister.Year is not null && !version.CoversYear(carRegister.Year.Value))
                {
                    ModelState.AddModelError(nameof(carRegister.VersionId), $"La versión {version.Name} es de {version.YearRange}; no coincide con el año {carRegister.Year}.");
                    return null;
                }

                versionName = version.Name;
            }

            return new CatalogSelection(make.Name, carModel.Name, versionName);
        }

        /// <summary>Active makes, plus models / versions for the current selection (so they survive a failed post).</summary>
        private async Task FillCatalogOptionsAsync(CarRegisterViewModel carRegister)
        {
            var makes = await makeClient.GetAllAsync(new CatalogQuery { IsActive = true });
            carRegister.MakeOptions = makes.Select(make => new LookupItem(make.Id, make.Name)).ToList();

            carRegister.ModelOptions = [];
            carRegister.VersionOptions = [];

            if (carRegister.MakeId is not null)
            {
                var models = await carModelClient.GetAllAsync(new CatalogQuery { MakeId = carRegister.MakeId, IsActive = true });
                carRegister.ModelOptions = models.Select(model => new LookupItem(model.Id, model.Name)).ToList();
            }

            if (carRegister.ModelId is not null)
            {
                var versions = await carVersionClient.GetAllAsync(new CatalogQuery { ModelId = carRegister.ModelId, IsActive = true });
                carRegister.VersionOptions = versions.Select(version => new LookupItem(version.Id, $"{version.Name} ({version.YearRange})")).ToList();
            }
        }
    }
}
