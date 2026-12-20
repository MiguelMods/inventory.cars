// @ClaudeCode: touch here - car data source contract (mock now, API later)
using inventory.cars.site.Models;

namespace inventory.cars.site.Services
{
    public interface ICarService
    {
        Task<IReadOnlyList<CarViewModel>> GetCarsAsync(string? search = null);

        /// <summary>Registers a new car in inventory and returns its id.</summary>
        Task<int> AddCarAsync(CarRegisterViewModel model);

        /// <summary>Links stored image URLs to a car.</summary>
        Task SetImagesAsync(int carId, Dictionary<ImageSection, IReadOnlyList<string>> images);
    }
}
