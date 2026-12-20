// @ClaudeCode: touch here - renews the API access token stored in the cookie before it expires
using System.Globalization;
using inventory.cars.site.Models.Auth;
using inventory.cars.site.Services.Clients;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Caching.Memory;

namespace inventory.cars.site.Services
{
    public class TokenRefreshCookieEvents(IAuthClient authClient, IMemoryCache cache) : CookieAuthenticationEvents
    {
        private static readonly TimeSpan RefreshWindow = TimeSpan.FromMinutes(1);

        public override async Task ValidatePrincipal(CookieValidatePrincipalContext context)
        {
            var expiresAtValue = context.Properties.GetTokenValue(AccountService.ExpiresAtName);
            var refreshToken = context.Properties.GetTokenValue(AccountService.RefreshTokenName);

            if (string.IsNullOrEmpty(refreshToken)
                || !DateTime.TryParse(expiresAtValue, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out var expiresAtUtc))
            {
                // Cookie from before the API login (or tampered): force a new sign-in
                await RejectAsync(context);
                return;
            }

            if (DateTime.UtcNow < expiresAtUtc - RefreshWindow)
            {
                return;
            }

            var result = await RefreshOnceAsync(refreshToken);
            if (!result.Succeeded || result.Value is null)
            {
                await RejectAsync(context);
                return;
            }

            AccountService.StoreTokens(context.Properties, result.Value);
            context.ShouldRenew = true;
        }

        /// <summary>
        /// Parallel requests (CSS, JS, images) can arrive with the same expired cookie; sharing one
        /// refresh call per token avoids the API treating the extra calls as refresh token reuse.
        /// </summary>
        private Task<ClientResult<AuthSessionModel>> RefreshOnceAsync(string refreshToken)
        {
            var lazy = cache.GetOrCreate($"auth-refresh:{refreshToken}", entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(1);
                return new Lazy<Task<ClientResult<AuthSessionModel>>>(() => authClient.RefreshAsync(refreshToken));
            })!;

            return lazy.Value;
        }

        private static async Task RejectAsync(CookieValidatePrincipalContext context)
        {
            context.RejectPrincipal();
            await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }
    }
}
