// @ClaudeCode: touch here - stores car images under wwwroot/uploads/cars/{id}/{section}/
using inventory.cars.site.Models;

namespace inventory.cars.site.Services
{
    public class LocalImageStorageService(IWebHostEnvironment environment) : IImageStorageService
    {
        public async Task<IReadOnlyList<string>> SaveAsync(int carId, ImageSection section, IEnumerable<IFormFile> files)
        {
            var sectionFolder = section.ToString().ToLowerInvariant();
            var folder = Path.Combine(environment.WebRootPath, "uploads", "cars", carId.ToString(), sectionFolder);
            var urls = new List<string>();

            foreach (var file in files)
            {
                // Extension comes from the file content, never from the user's file name
                var extension = ImageFileRules.GetImageExtension(file);
                if (extension is null)
                {
                    continue;
                }

                Directory.CreateDirectory(folder);
                var fileName = $"{Guid.NewGuid():N}{extension}";

                await using (var stream = File.Create(Path.Combine(folder, fileName)))
                {
                    await file.CopyToAsync(stream);
                }

                urls.Add($"/uploads/cars/{carId}/{sectionFolder}/{fileName}");
            }

            return urls;
        }
    }
}
