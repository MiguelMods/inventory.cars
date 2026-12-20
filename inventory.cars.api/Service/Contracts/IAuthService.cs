// @ClaudeCode: touch here - authentication use cases
using inventory.cars.api.Model.Request;
using inventory.cars.api.Model.Response;

namespace inventory.cars.api.Service.Contracts
{
    public interface IAuthService
    {
        /// <summary>Returns null when the credentials are invalid.</summary>
        Task<AuthResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);

        /// <summary>Rotates the refresh token; returns null when it is invalid, expired or revoked.</summary>
        Task<AuthResponse?> RefreshAsync(RefreshTokenRequest request, CancellationToken cancellationToken = default);

        Task LogoutAsync(RefreshTokenRequest request, CancellationToken cancellationToken = default);

        Task<UserResponse?> GetUserAsync(Guid userId, CancellationToken cancellationToken = default);
    }
}
