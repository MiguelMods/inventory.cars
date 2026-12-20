// @ClaudeCode: touch here - car image storage contract
using inventory.cars.site.Models;

namespace inventory.cars.site.Services
{
    public interface IImageStorageService
    {
        /// <summary>Saves the images of one section and returns their public URLs.</summary>
        Task<IReadOnlyList<string>> SaveAsync(int carId, ImageSection section, IEnumerable<IFormFile> files);
    }
}
