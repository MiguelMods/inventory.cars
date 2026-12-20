// @ClaudeCode: touch here - shared in-memory catalog data for the mock clients (lost on restart)
using inventory.cars.site.Models.Catalog;

namespace inventory.cars.site.Services.Clients
{
    public class MockCatalogStore
    {
        public sealed class MakeRecord
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public string? CountryOfOrigin { get; set; }
            public bool IsActive { get; set; } = true;
        }

        public sealed class ModelRecord
        {
            public int Id { get; set; }
            public int MakeId { get; set; }
            public string Name { get; set; } = string.Empty;
            public BodyType BodyType { get; set; }
            public bool IsActive { get; set; } = true;
        }

        public sealed class VersionRecord
        {
            public int Id { get; set; }
            public int ModelId { get; set; }
            public string Name { get; set; } = string.Empty;
            public int YearFrom { get; set; }
            public int? YearTo { get; set; }
            public bool IsActive { get; set; } = true;
        }

        public Lock Sync { get; } = new();

        public List<MakeRecord> Makes { get; } =
        [
            new() { Id = 1, Name = "Toyota", CountryOfOrigin = "Japón" },
            new() { Id = 2, Name = "Honda", CountryOfOrigin = "Japón" },
            new() { Id = 3, Name = "Hyundai", CountryOfOrigin = "Corea del Sur" },
            new() { Id = 4, Name = "Kia", CountryOfOrigin = "Corea del Sur" },
            new() { Id = 5, Name = "Nissan", CountryOfOrigin = "Japón" },
            new() { Id = 6, Name = "Mazda", CountryOfOrigin = "Japón" },
            new() { Id = 7, Name = "Ford", CountryOfOrigin = "Estados Unidos" },
            new() { Id = 8, Name = "Suzuki", CountryOfOrigin = "Japón", IsActive = false }
        ];

        public List<ModelRecord> Models { get; } =
        [
            new() { Id = 1, MakeId = 1, Name = "Passo", BodyType = BodyType.Hatchback },
            new() { Id = 2, MakeId = 1, Name = "Corolla", BodyType = BodyType.Sedan },
            new() { Id = 3, MakeId = 1, Name = "RAV4", BodyType = BodyType.Suv },
            new() { Id = 4, MakeId = 1, Name = "Hilux", BodyType = BodyType.Pickup },
            new() { Id = 5, MakeId = 2, Name = "Civic", BodyType = BodyType.Sedan },
            new() { Id = 6, MakeId = 2, Name = "CR-V", BodyType = BodyType.Suv },
            new() { Id = 7, MakeId = 2, Name = "Fit", BodyType = BodyType.Hatchback },
            new() { Id = 8, MakeId = 3, Name = "Tucson", BodyType = BodyType.Suv },
            new() { Id = 9, MakeId = 3, Name = "Elantra", BodyType = BodyType.Sedan },
            new() { Id = 10, MakeId = 4, Name = "Sportage", BodyType = BodyType.Suv },
            new() { Id = 11, MakeId = 4, Name = "Picanto", BodyType = BodyType.Hatchback },
            new() { Id = 12, MakeId = 5, Name = "Sentra", BodyType = BodyType.Sedan },
            new() { Id = 13, MakeId = 5, Name = "Note", BodyType = BodyType.Hatchback },
            new() { Id = 14, MakeId = 6, Name = "CX-5", BodyType = BodyType.Suv },
            new() { Id = 15, MakeId = 7, Name = "Explorer", BodyType = BodyType.Suv },
            new() { Id = 16, MakeId = 8, Name = "Swift", BodyType = BodyType.Hatchback }
        ];

        public List<VersionRecord> Versions { get; } =
        [
            new() { Id = 1, ModelId = 1, Name = "Moda", YearFrom = 2016 },
            new() { Id = 2, ModelId = 1, Name = "X", YearFrom = 2016 },
            new() { Id = 3, ModelId = 2, Name = "LE", YearFrom = 2019 },
            new() { Id = 4, ModelId = 2, Name = "SE", YearFrom = 2019 },
            new() { Id = 5, ModelId = 3, Name = "XLE", YearFrom = 2019 },
            new() { Id = 6, ModelId = 4, Name = "SR", YearFrom = 2016 },
            new() { Id = 7, ModelId = 4, Name = "SRV", YearFrom = 2016 },
            new() { Id = 8, ModelId = 5, Name = "EX", YearFrom = 2016, YearTo = 2021 },
            new() { Id = 9, ModelId = 5, Name = "Sport", YearFrom = 2022 },
            new() { Id = 10, ModelId = 6, Name = "LX", YearFrom = 2017 },
            new() { Id = 11, ModelId = 6, Name = "EX-L", YearFrom = 2017 },
            new() { Id = 12, ModelId = 8, Name = "GLS", YearFrom = 2016 },
            new() { Id = 13, ModelId = 10, Name = "LX", YearFrom = 2017 },
            new() { Id = 14, ModelId = 12, Name = "SV", YearFrom = 2020 },
            new() { Id = 15, ModelId = 14, Name = "Touring", YearFrom = 2017 },
            new() { Id = 16, ModelId = 15, Name = "XLT", YearFrom = 2020 }
        ];

        public static int NextId<T>(List<T> items, Func<T, int> getId) => items.Count == 0 ? 1 : items.Max(getId) + 1;

        public static bool Matches(string value, string? search) =>
            string.IsNullOrWhiteSpace(search) || value.Contains(search.Trim(), StringComparison.OrdinalIgnoreCase);

        public static bool SameName(string a, string b) => string.Equals(a.Trim(), b.Trim(), StringComparison.OrdinalIgnoreCase);
    }
}
