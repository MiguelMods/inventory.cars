// @ClaudeCode: touch here - JSON lookups for cascading dropdowns (any signed-in user)
using inventory.cars.site.Models.Catalog;
using inventory.cars.site.Services.Clients;
using Microsoft.AspNetCore.Mvc;

namespace inventory.cars.site.Controllers
{
    public class CatalogLookupController(ICarModelClient carModelClient, ICarVersionClient carVersionClient) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Models(int makeId)
        {
            var models = await carModelClient.GetAllAsync(new CatalogQuery { MakeId = makeId, IsActive = true });
            return Json(models.Select(model => new LookupItem(model.Id, model.Name)));
        }

        [HttpGet]
        public async Task<IActionResult> Versions(int modelId)
        {
            var versions = await carVersionClient.GetAllAsync(new CatalogQuery { ModelId = modelId, IsActive = true });
            return Json(versions.Select(version => new LookupItem(version.Id, $"{version.Name} ({version.YearRange})")));
        }
    }
}
