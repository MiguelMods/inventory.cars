using inventory.cars.site.Models;
using inventory.cars.site.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace inventory.cars.site.Controllers
{
    public class HomeController : Controller
    {
        // @ClaudeCode: touch here - dashboard with car list and summary
        private readonly ICarService _carService;

        public HomeController(ICarService carService)
        {
            _carService = carService;
        }

        public async Task<IActionResult> Index(string? search)
        {
            var allCars = await _carService.GetCarsAsync();
            var cars = string.IsNullOrWhiteSpace(search) ? allCars : await _carService.GetCarsAsync(search);

            var model = new DashboardViewModel
            {
                Cars = cars,
                Search = search,
                TotalCars = allCars.Count(car => car.Status != CarStatus.Sold),
                AvailableCars = allCars.Count(car => car.Status == CarStatus.Available),
                ReservedCars = allCars.Count(car => car.Status == CarStatus.Reserved),
                InventoryValueUsd = allCars.Where(car => car.Status != CarStatus.Sold).Sum(car => car.PriceUsd ?? 0) // @ClaudeCode: touch here - sale price is optional
            };

            return View(model);
        }
        // @ClaudeCode: end touch

        public IActionResult Privacy()
        {
            return View();
        }

        [AllowAnonymous] // @ClaudeCode: touch here - error page must work without login
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
