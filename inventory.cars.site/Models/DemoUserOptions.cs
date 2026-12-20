// @ClaudeCode: touch here - temporary demo user settings until the API handles login
namespace inventory.cars.site.Models
{
    public class DemoUserOptions
    {
        public const string SectionName = "DemoUser";

        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}
