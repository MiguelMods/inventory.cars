// @ClaudeCode: touch here - typed HttpClient for api/auth
using System.Net;
using inventory.cars.site.Models.Auth;

namespace inventory.cars.site.Services.Clients
{
    public class AuthClient(HttpClient httpClient, ILogger<AuthClient> logger) : IAuthClient
    {
        public Task<ClientResult<AuthSessionModel>> LoginAsync(string userName, string password, CancellationToken cancellationToken = default) =>
            PostForSessionAsync("api/auth/login", new { userName, password }, "Usuario o contraseña incorrectos.", cancellationToken);

        public Task<ClientResult<AuthSessionModel>> RefreshAsync(string refreshToken, CancellationToken cancellationToken = default) =>
            PostForSessionAsync("api/auth/refresh", new { refreshToken }, "La sesión expiró.", cancellationToken);

        public async Task LogoutAsync(string refreshToken, CancellationToken cancellationToken = default)
        {
            try
            {
                using var response = await httpClient.PostAsJsonAsync("api/auth/logout", new { refreshToken }, cancellationToken);
                if (!response.IsSuccessStatusCode)
                {
                    logger.LogWarning("API logout returned {StatusCode}", (int)response.StatusCode);
                }
            }
            catch (HttpRequestException ex)
            {
                // Local sign-out still happens; the refresh token simply expires on its own
                logger.LogWarning(ex, "API logout failed");
            }
        }

        private async Task<ClientResult<AuthSessionModel>> PostForSessionAsync(string path, object body, string unauthorizedMessage, CancellationToken cancellationToken)
        {
            try
            {
                using var response = await httpClient.PostAsJsonAsync(path, body, cancellationToken);

                if (response.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.BadRequest)
                {
                    return ClientResult<AuthSessionModel>.Fail(unauthorizedMessage);
                }

                response.EnsureSuccessStatusCode();
                var session = await response.Content.ReadFromJsonAsync<AuthSessionModel>(cancellationToken);
                return session is null
                    ? ClientResult<AuthSessionModel>.Fail("Respuesta inválida del servidor.")
                    : ClientResult<AuthSessionModel>.Ok(session);
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                logger.LogError(ex, "Auth API call to {Path} failed", path);
                return ClientResult<AuthSessionModel>.Fail("No fue posible conectar con el servidor. Intenta más tarde.");
            }
        }
    }
}
