// @ClaudeCode: touch here - login request
namespace inventory.cars.api.Model.Request
{
    public class LoginRequest
    {
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
