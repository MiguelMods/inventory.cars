// @ClaudeCode: touch here - calls the API auth endpoints
using inventory.cars.site.Models.Auth;

namespace inventory.cars.site.Services.Clients
{
    public interface IAuthClient
    {
        Task<ClientResult<AuthSessionModel>> LoginAsync(string userName, string password, CancellationToken cancellationToken = default);
        Task<ClientResult<AuthSessionModel>> RefreshAsync(string refreshToken, CancellationToken cancellationToken = default);
        Task LogoutAsync(string refreshToken, CancellationToken cancellationToken = default);
    }
}
