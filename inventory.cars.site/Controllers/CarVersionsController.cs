// @ClaudeCode: touch here - car versions catalog maintenance (admin only)
using inventory.cars.site.Models.Catalog;
using inventory.cars.site.Services.Clients;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace inventory.cars.site.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CarVersionsController(ICarVersionClient carVersionClient, ICarModelClient carModelClient, IMakeClient makeClient) : Controller
    {
        public async Task<IActionResult> Index(string? search, string? status, int? makeId)
        {
            status = CatalogStatus.Normalize(status);
            var items = await carVersionClient.GetAllAsync(new CatalogQuery { Search = search, IsActive = CatalogStatus.ToIsActive(status), MakeId = makeId });
            var makes = await makeClient.GetAllAsync();

            return View(new CatalogListViewModel<CarVersionViewModel>
            {
                Items = items,
                Search = search,
                Status = status,
                MakeId = makeId,
                MakeOptions = makes.Select(make => new LookupItem(make.Id, make.Name)).ToList()
            });
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var form = new CarVersionFormViewModel();
            await FillOptionsAsync(form);
            return View(form);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CarVersionFormViewModel form)
        {
            if (ModelState.IsValid)
            {
                var result = await carVersionClient.CreateAsync(form);
                if (result.Succeeded)
                {
                    TempData["SuccessMessage"] = $"Versión \"{form.Name.Trim()}\" creada.";
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddClientError(result);
            }

            await FillOptionsAsync(form);
            return View(form);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var version = await carVersionClient.GetByIdAsync(id);
            if (version is null)
            {
                return NotFound();
            }

            var form = new CarVersionFormViewModel
            {
                Id = version.Id,
                MakeId = version.MakeId,
                ModelId = version.ModelId,
                Name = version.Name,
                YearFrom = version.YearFrom,
                YearTo = version.YearTo
            };
            await FillOptionsAsync(form);
            return View(form);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CarVersionFormViewModel form)
        {
            form.Id = id;
            if (ModelState.IsValid)
            {
                var result = await carVersionClient.UpdateAsync(id, form);
                if (result.Succeeded)
                {
                    TempData["SuccessMessage"] = $"Versión \"{form.Name.Trim()}\" actualizada.";
                    return RedirectToAction(nameof(Index));
                }

                ModelState.AddClientError(result);
            }

            await FillOptionsAsync(form);
            return View(form);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SetActive(int id, bool isActive)
        {
            var result = await carVersionClient.SetActiveAsync(id, isActive);
            TempData[result.Succeeded ? "SuccessMessage" : "ErrorMessage"] = result.Succeeded
                ? (isActive ? "Versión activada." : "Versión desactivada.")
                : result.Error;

            return RedirectToAction(nameof(Index));
        }

        /// <summary>Active makes, plus active models of the selected make; keeps current values visible when editing.</summary>
        private async Task FillOptionsAsync(CarVersionFormViewModel form)
        {
            var makes = await makeClient.GetAllAsync();
            form.MakeOptions = makes
                .Where(make => make.IsActive || make.Id == form.MakeId)
                .Select(make => new LookupItem(make.Id, make.Name))
                .ToList();

            if (form.MakeId is null)
            {
                form.ModelOptions = [];
                return;
            }

            var models = await carModelClient.GetAllAsync(new CatalogQuery { MakeId = form.MakeId });
            form.ModelOptions = models
                .Where(model => model.IsActive || model.Id == form.ModelId)
                .Select(model => new LookupItem(model.Id, model.Name))
                .ToList();
        }
    }
}
