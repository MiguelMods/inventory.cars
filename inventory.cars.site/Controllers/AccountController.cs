// @ClaudeCode: touch here - cookie logic delegated to IAccountService
using inventory.cars.site.Models;
using inventory.cars.site.Services;
using inventory.cars.site.Services.Clients;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace inventory.cars.site.Controllers
{
    public class AccountController(IAccountService accountService) : Controller
    {
        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }

            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // @ClaudeCode: touch here - API returns the error (bad credentials or server unavailable)
            var result = await accountService.SignInAsync(model.UserName, model.Password, model.RememberMe);
            if (!result.Succeeded)
            {
                ModelState.AddClientError(result);
                return View(model);
            }

            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            {
                return LocalRedirect(model.ReturnUrl);
            }

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await accountService.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }
    }
}
