// @ClaudeCode: touch here - in-memory refresh token store; swap for EF Core later
using System.Collections.Concurrent;
using inventory.cars.api.Entities;
using inventory.cars.api.Repositories.Contracts;

namespace inventory.cars.api.Repositories.Implementations
{
    public class InMemoryRefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly ConcurrentDictionary<string, RefreshToken> _tokens = new();

        public Task AddAsync(RefreshToken token, CancellationToken cancellationToken = default)
        {
            _tokens[token.TokenHash] = token;
            return Task.CompletedTask;
        }

        public Task<RefreshToken?> GetByHashAsync(string tokenHash, CancellationToken cancellationToken = default) =>
            Task.FromResult(_tokens.GetValueOrDefault(tokenHash));

        public Task UpdateAsync(RefreshToken token, CancellationToken cancellationToken = default)
        {
            _tokens[token.TokenHash] = token;
            return Task.CompletedTask;
        }

        public Task RevokeAllForUserAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            var now = DateTime.UtcNow;
            foreach (var token in _tokens.Values.Where(t => t.UserId == userId && t.RevokedAtUtc is null))
            {
                token.RevokedAtUtc = now;
            }

            return Task.CompletedTask;
        }
    }
}
