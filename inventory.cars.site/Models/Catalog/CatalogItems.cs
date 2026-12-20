// @ClaudeCode: touch here - catalog read models (make, model, version)
namespace inventory.cars.site.Models.Catalog
{
    public class MakeViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? CountryOfOrigin { get; set; }
        public bool IsActive { get; set; } = true;
        public int ModelCount { get; set; }
    }

    public class CarModelViewModel
    {
        public int Id { get; set; }
        public int MakeId { get; set; }
        public string MakeName { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public BodyType BodyType { get; set; }
        public bool IsActive { get; set; } = true;
        public int VersionCount { get; set; }
    }

    public class CarVersionViewModel
    {
        public int Id { get; set; }
        public int ModelId { get; set; }
        public string ModelName { get; set; } = string.Empty;
        public int MakeId { get; set; }
        public string MakeName { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int YearFrom { get; set; }
        public int? YearTo { get; set; }
        public bool IsActive { get; set; } = true;

        public string YearRange => YearTo is null ? $"{YearFrom} – actual" : $"{YearFrom} – {YearTo}";

        public bool CoversYear(int year) => year >= YearFrom && (YearTo is null || year <= YearTo);
    }

    /// <summary>Filters shared by all catalog lists.</summary>
    public class CatalogQuery
    {
        public string? Search { get; set; }
        public bool? IsActive { get; set; }
        public int? MakeId { get; set; }
        public int? ModelId { get; set; }
    }

    /// <summary>Id/name pair for dropdowns and the cascading JSON endpoints.</summary>
    public record LookupItem(int Id, string Name);

    /// <summary>Filter bar shared by catalog lists (_CatalogFilter partial).</summary>
    public class CatalogFilterViewModel
    {
        public string? Search { get; set; }
        public string Status { get; set; } = CatalogStatus.All;
        public int? MakeId { get; set; }
        public IReadOnlyList<LookupItem> MakeOptions { get; set; } = [];
        public string SearchPlaceholder { get; set; } = "Buscar…";
    }

    public class CatalogListViewModel<TItem> : CatalogFilterViewModel
    {
        public IReadOnlyList<TItem> Items { get; set; } = [];
    }

    public static class CatalogStatus
    {
        public const string All = "all";
        public const string Active = "active";
        public const string Inactive = "inactive";

        public static bool? ToIsActive(string? status) => status switch
        {
            Active => true,
            Inactive => false,
            _ => null
        };

        public static string Normalize(string? status) => status is Active or Inactive ? status : All;
    }
}
