// @ClaudeCode: touch here - makes catalog maintenance (admin only)
using inventory.cars.site.Models.Catalog;
using inventory.cars.site.Services.Clients;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace inventory.cars.site.Controllers
{
    [Authorize(Roles = "Admin")]
    public class MakesController(IMakeClient makeClient) : Controller
    {
        public async Task<IActionResult> Index(string? search, string? status)
        {
            status = CatalogStatus.Normalize(status);
            var items = await makeClient.GetAllAsync(new CatalogQuery { Search = search, IsActive = CatalogStatus.ToIsActive(status) });

            return View(new CatalogListViewModel<MakeViewModel> { Items = items, Search = search, Status = status });
        }

        [HttpGet]
        public IActionResult Create() => View(new MakeFormViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MakeFormViewModel form)
        {
            if (!ModelState.IsValid)
            {
                return View(form);
            }

            var result = await makeClient.CreateAsync(form);
            if (!result.Succeeded)
            {
                ModelState.AddClientError(result);
                return View(form);
            }

            TempData["SuccessMessage"] = $"Marca \"{form.Name.Trim()}\" creada.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var make = await makeClient.GetByIdAsync(id);
            if (make is null)
            {
                return NotFound();
            }

            return View(new MakeFormViewModel { Id = make.Id, Name = make.Name, CountryOfOrigin = make.CountryOfOrigin });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MakeFormViewModel form)
        {
            form.Id = id;
            if (!ModelState.IsValid)
            {
                return View(form);
            }

            var result = await makeClient.UpdateAsync(id, form);
            if (!result.Succeeded)
            {
                ModelState.AddClientError(result);
                return View(form);
            }

            TempData["SuccessMessage"] = $"Marca \"{form.Name.Trim()}\" actualizada.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetActive(int id, bool isActive)
        {
            var result = await makeClient.SetActiveAsync(id, isActive);
            TempData[result.Succeeded ? "SuccessMessage" : "ErrorMessage"] = result.Succeeded
                ? (isActive ? "Marca activada." : "Marca desactivada.")
                : result.Error;

            return RedirectToAction(nameof(Index));
        }
    }
}
