// @ClaudeCode: touch here - in-memory sample cars until the API is ready
using inventory.cars.site.Models;

namespace inventory.cars.site.Services
{
    public class MockCarService : ICarService
    {
        // @ClaudeCode: touch here - mutable in-memory list so new cars can be added (lost on restart)
        private readonly Lock _sync = new();
        private readonly List<CarViewModel> _cars =
        [
            new() { Id = 1, Make = "Toyota", Model = "Corolla", Year = 2022, Color = "Blanco", Mileage = 28500, MileageUnit = MileageUnit.Kilometers, Condition = CarCondition.Excellent, Status = CarStatus.Available, PriceUsd = 19800, PriceDop = 1188000, Location = "Patio A - Fila 1", KeyLocation = "Caja 01" },
            new() { Id = 2, Make = "Honda", Model = "CR-V", Year = 2021, Color = "Gris", Mileage = 41200, MileageUnit = MileageUnit.Kilometers, Condition = CarCondition.Good, Status = CarStatus.Available, PriceUsd = 26500, PriceDop = 1590000, Location = "Patio A - Fila 2", KeyLocation = "Caja 02" },
            new() { Id = 3, Make = "Hyundai", Model = "Tucson", Year = 2023, Color = "Azul", Mileage = 12000, MileageUnit = MileageUnit.Kilometers, Condition = CarCondition.Excellent, Status = CarStatus.Reserved, PriceUsd = 29900, PriceDop = 1794000, Location = "Showroom", KeyLocation = "Oficina ventas" },
            new() { Id = 4, Make = "Kia", Model = "Sportage", Year = 2020, Color = "Negro", Mileage = 38600, MileageUnit = MileageUnit.Miles, Condition = CarCondition.Good, Status = CarStatus.Available, PriceUsd = 21400, PriceDop = 1284000, Location = "Patio B - Fila 1", KeyLocation = "Caja 04" },
            new() { Id = 5, Make = "Nissan", Model = "Sentra", Year = 2019, Color = "Rojo", Mileage = 67300, MileageUnit = MileageUnit.Kilometers, Condition = CarCondition.Poor, Status = CarStatus.Available, PriceUsd = 11900, PriceDop = 714000, Location = "Taller", KeyLocation = "Taller" },
            new() { Id = 6, Make = "Toyota", Model = "Hilux", Year = 2022, Color = "Plata", Mileage = 35800, MileageUnit = MileageUnit.Kilometers, Condition = CarCondition.Excellent, Status = CarStatus.Sold, PriceUsd = 38500, PriceDop = 2310000, Location = "Entregado", KeyLocation = "Cliente" },
            new() { Id = 7, Make = "Mazda", Model = "CX-5", Year = 2021, Color = "Rojo", Mileage = 29400, MileageUnit = MileageUnit.Miles, Condition = CarCondition.Good, Status = CarStatus.Available, PriceUsd = 24700, PriceDop = 1482000, Location = "Patio B - Fila 2", KeyLocation = "Caja 07" },
            new() { Id = 8, Make = "Ford", Model = "Explorer", Year = 2020, Color = "Blanco", Mileage = 52100, MileageUnit = MileageUnit.Miles, Condition = CarCondition.Good, Status = CarStatus.Reserved, PriceUsd = 31200, PriceDop = 1872000, Location = "Showroom", KeyLocation = "Oficina ventas" }
        ];

        public Task<IReadOnlyList<CarViewModel>> GetCarsAsync(string? search = null)
        {
            List<CarViewModel> snapshot;
            lock (_sync)
            {
                // Newest first
                snapshot = _cars.OrderByDescending(car => car.Id).ToList();
            }

            if (string.IsNullOrWhiteSpace(search))
            {
                return Task.FromResult<IReadOnlyList<CarViewModel>>(snapshot);
            }

            var term = search.Trim();
            IReadOnlyList<CarViewModel> filtered = snapshot
                .Where(car =>
                    car.Make.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    car.Model.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    (car.Version ?? string.Empty).Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    car.Color.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    car.Location.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    car.Vin.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                    car.Year.ToString().Contains(term))
                .ToList();

            return Task.FromResult(filtered);
        }

        // @ClaudeCode: touch here - register new car (in memory only)
        public Task<int> AddCarAsync(CarRegisterViewModel model, CatalogSelection selection)
        {
            lock (_sync)
            {
                var car = new CarViewModel
                {
                    Id = _cars.Count == 0 ? 1 : _cars.Max(existing => existing.Id) + 1,
                    // @ClaudeCode: touch here - names come from the catalogs
                    Make = selection.MakeName,
                    Model = selection.ModelName,
                    Version = selection.VersionName,
                    Year = model.Year ?? 0,
                    Color = model.Color.Trim(),
                    Vin = model.Vin.Trim().ToUpperInvariant(),
                    Mileage = model.Mileage ?? 0,
                    MileageUnit = model.MileageUnit ?? MileageUnit.Kilometers,
                    Condition = model.ExteriorCondition ?? CarCondition.Good,
                    Status = CarStatus.Available,
                    Location = "Por asignar",
                    KeyLocation = "Por asignar"
                };

                _cars.Add(car);
                return Task.FromResult(car.Id);
            }
        }

        public Task SetImagesAsync(int carId, Dictionary<ImageSection, IReadOnlyList<string>> images)
        {
            lock (_sync)
            {
                var car = _cars.FirstOrDefault(existing => existing.Id == carId);
                if (car is not null)
                {
                    car.Images = images;
                }
            }

            return Task.CompletedTask;
        }
    }
}
