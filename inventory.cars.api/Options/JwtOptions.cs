// @ClaudeCode: touch here - JWT settings bound from the "Jwt" section
namespace inventory.cars.api.Options
{
    public class JwtOptions
    {
        public const string SectionName = "Jwt";

        public string Issuer { get; set; } = string.Empty;
        public string Audience { get; set; } = string.Empty;

        /// <summary>HMAC key, at least 32 characters. Keep it out of source control outside development.</summary>
        public string SigningKey { get; set; } = string.Empty;

        public int AccessTokenMinutes { get; set; } = 15;
        public int RefreshTokenDays { get; set; } = 7;
    }
}
