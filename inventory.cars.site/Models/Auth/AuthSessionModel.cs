// @ClaudeCode: touch here - mirrors the API AuthResponse / UserResponse
namespace inventory.cars.site.Models.Auth
{
    public class AuthSessionModel
    {
        public string AccessToken { get; set; } = string.Empty;
        public DateTime AccessTokenExpiresAtUtc { get; set; }
        public string RefreshToken { get; set; } = string.Empty;
        public DateTime RefreshTokenExpiresAtUtc { get; set; }
        public AuthUserModel User { get; set; } = new();
    }

    public class AuthUserModel
    {
        public Guid Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }
}
