// @ClaudeCode: touch here - car registration (vehicle intake)
using inventory.cars.site.Models;
using inventory.cars.site.Services;
using Microsoft.AspNetCore.Mvc;

namespace inventory.cars.site.Controllers
{
    public class CarsController(ICarService carService, IImageStorageService imageStorage) : Controller
    {
        // 5 sections x 5 images x 5 MB + form fields
        private const long MaxRequestBytes = 130_000_000;

        [HttpGet]
        public IActionResult Create()
        {
            return View(new CarRegisterViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [RequestSizeLimit(MaxRequestBytes)]
        [RequestFormLimits(MultipartBodyLengthLimit = MaxRequestBytes)]
        public async Task<IActionResult> Create(CarRegisterViewModel carRegister)
        {
            if (!ModelState.IsValid)
            {
                return View(carRegister);
            }

            var carId = await carService.AddCarAsync(carRegister);

            var images = new Dictionary<ImageSection, IReadOnlyList<string>>();
            foreach (var (section, files) in carRegister.GetImagesBySection())
            {
                if (files.Count > 0)
                {
                    images[section] = await imageStorage.SaveAsync(carId, section, files);
                }
            }

            await carService.SetImagesAsync(carId, images);

            TempData["SuccessMessage"] = $"{carRegister.Make} {carRegister.Model} {carRegister.Year} se registró en el inventario.";
            return RedirectToAction("Index", "Home");
        }
    }
}
