// @ClaudeCode: touch here - inventory.cars.api connection settings
namespace inventory.cars.site.Models
{
    public class ApiOptions
    {
        public const string SectionName = "Api";

        public string BaseUrl { get; set; } = string.Empty;
    }
}
