// @ClaudeCode: touch here - cookie sign-in / sign-out moved out of AccountController
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using inventory.cars.site.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.Extensions.Options;

namespace inventory.cars.site.Services
{
    public class AccountService(IOptions<DemoUserOptions> demoUser, IHttpContextAccessor httpContextAccessor) : IAccountService
    {
        private readonly DemoUserOptions _demoUser = demoUser.Value;

        private HttpContext HttpContext =>
            httpContextAccessor.HttpContext ?? throw new InvalidOperationException("No active HttpContext.");

        public async Task<bool> SignInAsync(string userName, string password, bool rememberMe)
        {
            // Temporary check against the demo user; replace with an API call later
            if (!IsValidDemoUser(userName, password))
            {
                return false;
            }

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, _demoUser.UserName),
                new(ClaimTypes.Name, string.IsNullOrWhiteSpace(_demoUser.DisplayName) ? _demoUser.UserName : _demoUser.DisplayName),
                new(ClaimTypes.Role, _demoUser.Role)
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var properties = new AuthenticationProperties { IsPersistent = rememberMe };

            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity), properties);
            return true;
        }

        public Task SignOutAsync()
        {
            return HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        }

        private bool IsValidDemoUser(string userName, string password)
        {
            if (string.IsNullOrEmpty(_demoUser.UserName) || string.IsNullOrEmpty(_demoUser.Password))
            {
                return false;
            }

            var userMatches = string.Equals(userName, _demoUser.UserName, StringComparison.OrdinalIgnoreCase);
            var passwordMatches = CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(password),
                Encoding.UTF8.GetBytes(_demoUser.Password));

            return userMatches && passwordMatches;
        }
    }
}
