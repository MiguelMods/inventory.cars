// @ClaudeCode: touch here - token creation contract
using inventory.cars.api.Entities;
using inventory.cars.api.Model.Token;

namespace inventory.cars.api.Service.Contracts
{
    public interface ITokenService
    {
        // @ClaudeCode: touch here - concrete result types instead of tuples
        AccessTokenResult CreateAccessToken(User user);

        /// <summary>Returns the plain token (sent to the client) and its SHA-256 hash (stored).</summary>
        RefreshTokenResult CreateRefreshToken();

        string HashRefreshToken(string token);
    }
}
