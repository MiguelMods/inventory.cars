// @ClaudeCode: touch here - plain refresh token (sent to the client) and its hash (stored) (replaces tuple return)
namespace inventory.cars.api.Model.Token
{
    public class RefreshTokenResult
    {
        public string Token { get; set; } = string.Empty;
        public string TokenHash { get; set; } = string.Empty;
    }
}
