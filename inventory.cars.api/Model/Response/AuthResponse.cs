// @ClaudeCode: touch here - tokens returned by login and refresh
namespace inventory.cars.api.Model.Response
{
    public class AuthResponse
    {
        public string AccessToken { get; set; } = string.Empty;
        public DateTime AccessTokenExpiresAtUtc { get; set; }
        public string RefreshToken { get; set; } = string.Empty;
        public DateTime RefreshTokenExpiresAtUtc { get; set; }
        public UserResponse User { get; set; } = new();
    }
}
