// @ClaudeCode: touch here - cookie sign-in now validates against the API and stores the JWT tokens in the cookie
using System.Globalization;
using System.Security.Claims;
using inventory.cars.site.Models.Auth;
using inventory.cars.site.Services.Clients;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace inventory.cars.site.Services
{
    public class AccountService(IAuthClient authClient, IHttpContextAccessor httpContextAccessor)
        : IAccountService
    {
        public const string AccessTokenName = "access_token";
        public const string RefreshTokenName = "refresh_token";
        public const string ExpiresAtName = "expires_at";

        private HttpContext HttpContext =>
            httpContextAccessor.HttpContext
            ?? throw new InvalidOperationException("No active HttpContext.");

        public async Task<ClientResult> SignInAsync(
            string userName,
            string password,
            bool rememberMe
        )
        {
            var result = await authClient.LoginAsync(
                userName,
                password,
                HttpContext.RequestAborted
            );
            if (!result.Succeeded || result.Value is null)
            {
                return result;
            }

            var session = result.Value;
            var identity = new ClaimsIdentity(
                BuildClaims(session.User),
                CookieAuthenticationDefaults.AuthenticationScheme
            );
            var properties = new AuthenticationProperties { IsPersistent = rememberMe };
            StoreTokens(properties, session);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity),
                properties
            );
            return ClientResult.Ok();
        }

        public async Task SignOutAsync()
        {
            var refreshToken = await HttpContext.GetTokenAsync(RefreshTokenName);
            if (!string.IsNullOrEmpty(refreshToken))
            {
                await authClient.LogoutAsync(refreshToken, HttpContext.RequestAborted);
            }

            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }

        /// <summary>Writes the API tokens into the cookie properties (the cookie is encrypted).</summary>
        public static void StoreTokens(
            AuthenticationProperties properties,
            AuthSessionModel session
        )
        {
            properties.StoreTokens([
                new AuthenticationToken { Name = AccessTokenName, Value = session.AccessToken },
                new AuthenticationToken { Name = RefreshTokenName, Value = session.RefreshToken },
                new AuthenticationToken
                {
                    Name = ExpiresAtName,
                    Value = session.AccessTokenExpiresAtUtc.ToString(
                        "o",
                        CultureInfo.InvariantCulture
                    ),
                },
            ]);
        }

        private static List<Claim> BuildClaims(AuthUserModel user) =>
            [
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(
                    ClaimTypes.Name,
                    string.IsNullOrWhiteSpace(user.DisplayName) ? user.UserName : user.DisplayName
                ),
                new("username", user.UserName),
                new(ClaimTypes.Role, user.Role),
            ];
    }
}
