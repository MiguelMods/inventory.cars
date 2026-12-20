// @ClaudeCode: touch here - signs JWT access tokens and generates random refresh tokens
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using inventory.cars.api.Entities;
using inventory.cars.api.Model.Token;
using inventory.cars.api.Options;
using inventory.cars.api.Service.Contracts;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace inventory.cars.api.Service.Implementations
{
    public class TokenService(IOptions<JwtOptions> jwtOptions) : ITokenService
    {
        private readonly JwtOptions _jwt = jwtOptions.Value;

        // @ClaudeCode: touch here - returns AccessTokenResult instead of a tuple
        public AccessTokenResult CreateAccessToken(User user)
        {
            var expiresAtUtc = DateTime.UtcNow.AddMinutes(_jwt.AccessTokenMinutes);

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new(JwtRegisteredClaimNames.UniqueName, user.UserName),
                new(JwtRegisteredClaimNames.Name, string.IsNullOrWhiteSpace(user.DisplayName) ? user.UserName : user.DisplayName),
                new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new("role", user.Role)
            };

            var credentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.SigningKey)),
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _jwt.Issuer,
                audience: _jwt.Audience,
                claims: claims,
                expires: expiresAtUtc,
                signingCredentials: credentials);

            return new AccessTokenResult
            {
                Token = new JwtSecurityTokenHandler().WriteToken(token),
                ExpiresAtUtc = expiresAtUtc
            };
        }

        // @ClaudeCode: touch here - returns RefreshTokenResult instead of a tuple
        public RefreshTokenResult CreateRefreshToken()
        {
            var token = Base64UrlEncoder.Encode(RandomNumberGenerator.GetBytes(64));
            return new RefreshTokenResult
            {
                Token = token,
                TokenHash = HashRefreshToken(token)
            };
        }

        public string HashRefreshToken(string token) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
    }
}
