// @ClaudeCode: touch here - car data source contract (mock now, API later)
using inventory.cars.site.Models;

namespace inventory.cars.site.Services
{
    public interface ICarService
    {
        Task<IReadOnlyList<CarViewModel>> GetCarsAsync(string? search = null);
    }
}
