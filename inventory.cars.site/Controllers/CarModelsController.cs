// @ClaudeCode: touch here - car models catalog maintenance (admin only)
using inventory.cars.site.Models.Catalog;
using inventory.cars.site.Services.Clients;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace inventory.cars.site.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CarModelsController(ICarModelClient carModelClient, IMakeClient makeClient) : Controller
    {
        public async Task<IActionResult> Index(string? search, string? status, int? makeId)
        {
            status = CatalogStatus.Normalize(status);
            var items = await carModelClient.GetAllAsync(new CatalogQuery { Search = search, IsActive = CatalogStatus.ToIsActive(status), MakeId = makeId });

            return View(new CatalogListViewModel<CarModelViewModel>
            {
                Items = items,
                Search = search,
                Status = status,
                MakeId = makeId,
                MakeOptions = await GetMakeOptionsAsync(activeOnly: false)
            });
        }

        [HttpGet]
        public async Task<IActionResult> Create(int? makeId)
        {
            return View(new CarModelFormViewModel { MakeId = makeId, MakeOptions = await GetMakeOptionsAsync() });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CarModelFormViewModel form)
        {
            if (ModelState.IsValid)
            {
                var result = await carModelClient.CreateAsync(form);
                if (result.Succeeded)
                {
                    TempData["SuccessMessage"] = $"Modelo \"{form.Name.Trim()}\" creado.";
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddClientError(result);
            }

            form.MakeOptions = await GetMakeOptionsAsync();
            return View(form);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var model = await carModelClient.GetByIdAsync(id);
            if (model is null)
            {
                return NotFound();
            }

            return View(new CarModelFormViewModel
            {
                Id = model.Id,
                MakeId = model.MakeId,
                Name = model.Name,
                BodyType = model.BodyType,
                MakeOptions = await GetMakeOptionsAsync(includeId: model.MakeId)
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CarModelFormViewModel form)
        {
            form.Id = id;
            if (ModelState.IsValid)
            {
                var result = await carModelClient.UpdateAsync(id, form);
                if (result.Succeeded)
                {
                    TempData["SuccessMessage"] = $"Modelo \"{form.Name.Trim()}\" actualizado.";
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddClientError(result);
            }

            form.MakeOptions = await GetMakeOptionsAsync(includeId: form.MakeId);
            return View(form);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetActive(int id, bool isActive)
        {
            var result = await carModelClient.SetActiveAsync(id, isActive);
            TempData[result.Succeeded ? "SuccessMessage" : "ErrorMessage"] = result.Succeeded
                ? (isActive ? "Modelo activado." : "Modelo desactivado.")
                : result.Error;

            return RedirectToAction(nameof(Index));
        }

        /// <summary>Active makes for dropdowns; includeId keeps the current (maybe inactive) make visible when editing.</summary>
        private async Task<IReadOnlyList<LookupItem>> GetMakeOptionsAsync(bool activeOnly = true, int? includeId = null)
        {
            var makes = await makeClient.GetAllAsync();
            return makes
                .Where(make => !activeOnly || make.IsActive || make.Id == includeId)
                .Select(make => new LookupItem(make.Id, make.IsActive ? make.Name : $"{make.Name} (inactiva)"))
                .ToList();
        }
    }
}
