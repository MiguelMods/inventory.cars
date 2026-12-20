// @ClaudeCode: touch here - signed access token and its expiration (replaces tuple return)
namespace inventory.cars.api.Model.Token
{
    public class AccessTokenResult
    {
        public string Token { get; set; } = string.Empty;
        public DateTime ExpiresAtUtc { get; set; }
    }
}
