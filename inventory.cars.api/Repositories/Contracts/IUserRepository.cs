// @ClaudeCode: touch here - user data access contract
using inventory.cars.api.Entities;

namespace inventory.cars.api.Repositories.Contracts
{
    public interface IUserRepository
    {
        Task<User?> GetByUserNameAsync(string userName, CancellationToken cancellationToken = default);
        Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
