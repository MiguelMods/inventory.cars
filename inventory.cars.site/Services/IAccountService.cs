// @ClaudeCode: touch here - sign-in / sign-out contract
namespace inventory.cars.site.Services
{
    public interface IAccountService
    {
        /// <summary>Validates the credentials and, when valid, issues the auth cookie.</summary>
        Task<bool> SignInAsync(string userName, string password, bool rememberMe);

        /// <summary>Removes the auth cookie.</summary>
        Task SignOutAsync();
    }
}
