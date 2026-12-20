// @ClaudeCode: touch here - in-memory users seeded from configuration; swap for EF Core later
using inventory.cars.api.Entities;
using inventory.cars.api.Repositories.Contracts;
using Microsoft.AspNetCore.Identity;

namespace inventory.cars.api.Repositories.Implementations
{
    public class InMemoryUserRepository : IUserRepository
    {
        private readonly List<User> _users = [];

        public InMemoryUserRepository(IConfiguration configuration, IPasswordHasher<User> passwordHasher)
        {
            // Seed users come from "SeedUsers" (development only); passwords are hashed on startup
            foreach (var seed in configuration.GetSection("SeedUsers").GetChildren())
            {
                var user = new User
                {
                    UserName = seed["UserName"] ?? string.Empty,
                    DisplayName = seed["DisplayName"] ?? string.Empty,
                    Role = seed["Role"] ?? string.Empty
                };
                user.PasswordHash = passwordHasher.HashPassword(user, seed["Password"] ?? string.Empty);
                _users.Add(user);
            }
        }

        public Task<User?> GetByUserNameAsync(string userName, CancellationToken cancellationToken = default) =>
            Task.FromResult(_users.FirstOrDefault(u => string.Equals(u.UserName, userName, StringComparison.OrdinalIgnoreCase)));

        public Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
            Task.FromResult(_users.FirstOrDefault(u => u.Id == id));
    }
}
