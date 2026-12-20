// @ClaudeCode: touch here - sign-in / sign-out contract (now backed by the API)
using inventory.cars.site.Services.Clients;

namespace inventory.cars.site.Services
{
    public interface IAccountService
    {
        /// <summary>Validates the credentials against the API and, when valid, issues the auth cookie with the tokens.</summary>
        Task<ClientResult> SignInAsync(string userName, string password, bool rememberMe);

        /// <summary>Revokes the refresh token in the API and removes the auth cookie.</summary>
        Task SignOutAsync();
    }
}
