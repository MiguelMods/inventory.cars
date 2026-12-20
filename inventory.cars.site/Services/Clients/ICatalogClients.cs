// @ClaudeCode: touch here - catalog clients (mock now; swap for HttpClient-based API clients later)
using inventory.cars.site.Models.Catalog;

namespace inventory.cars.site.Services.Clients
{
    public interface IMakeClient
    {
        Task<IReadOnlyList<MakeViewModel>> GetAllAsync(CatalogQuery? query = null);
        Task<MakeViewModel?> GetByIdAsync(int id);
        Task<ClientResult<int>> CreateAsync(MakeFormViewModel form);
        Task<ClientResult> UpdateAsync(int id, MakeFormViewModel form);
        Task<ClientResult> SetActiveAsync(int id, bool isActive);
    }

    public interface ICarModelClient
    {
        Task<IReadOnlyList<CarModelViewModel>> GetAllAsync(CatalogQuery? query = null);
        Task<CarModelViewModel?> GetByIdAsync(int id);
        Task<ClientResult<int>> CreateAsync(CarModelFormViewModel form);
        Task<ClientResult> UpdateAsync(int id, CarModelFormViewModel form);
        Task<ClientResult> SetActiveAsync(int id, bool isActive);
    }

    public interface ICarVersionClient
    {
        Task<IReadOnlyList<CarVersionViewModel>> GetAllAsync(CatalogQuery? query = null);
        Task<CarVersionViewModel?> GetByIdAsync(int id);
        Task<ClientResult<int>> CreateAsync(CarVersionFormViewModel form);
        Task<ClientResult> UpdateAsync(int id, CarVersionFormViewModel form);
        Task<ClientResult> SetActiveAsync(int id, bool isActive);
    }
}
