// @ClaudeCode: touch here - login, refresh token rotation and logout
using inventory.cars.api.Entities;
using inventory.cars.api.Model.Request;
using inventory.cars.api.Model.Response;
using inventory.cars.api.Options;
using inventory.cars.api.Repositories.Contracts;
using inventory.cars.api.Service.Contracts;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace inventory.cars.api.Service.Implementations
{
    public class AuthService(
        IUserRepository userRepository,
        IRefreshTokenRepository refreshTokenRepository,
        ITokenService tokenService,
        IPasswordHasher<User> passwordHasher,
        IOptions<JwtOptions> jwtOptions,
        ILogger<AuthService> logger) : IAuthService
    {
        private readonly JwtOptions _jwt = jwtOptions.Value;

        public async Task<AuthResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default)
        {
            var user = await userRepository.GetByUserNameAsync(request.UserName, cancellationToken);
            if (user is null || !user.IsActive)
            {
                return null;
            }

            var result = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
            if (result == PasswordVerificationResult.Failed)
            {
                return null;
            }

            return await IssueTokensAsync(user, cancellationToken);
        }

        public async Task<AuthResponse?> RefreshAsync(RefreshTokenRequest request, CancellationToken cancellationToken = default)
        {
            var hash = tokenService.HashRefreshToken(request.RefreshToken);
            var stored = await refreshTokenRepository.GetByHashAsync(hash, cancellationToken);
            if (stored is null)
            {
                return null;
            }

            if (stored.RevokedAtUtc is not null)
            {
                // A revoked token being reused may mean it was stolen: revoke the whole session set
                logger.LogWarning("Revoked refresh token reused for user {UserId}", stored.UserId);
                await refreshTokenRepository.RevokeAllForUserAsync(stored.UserId, cancellationToken);
                return null;
            }

            if (!stored.IsActive)
            {
                return null;
            }

            var user = await userRepository.GetByIdAsync(stored.UserId, cancellationToken);
            if (user is null || !user.IsActive)
            {
                return null;
            }

            var response = await IssueTokensAsync(user, cancellationToken);

            stored.RevokedAtUtc = DateTime.UtcNow;
            stored.ReplacedByTokenHash = tokenService.HashRefreshToken(response.RefreshToken);
            await refreshTokenRepository.UpdateAsync(stored, cancellationToken);

            return response;
        }

        public async Task LogoutAsync(RefreshTokenRequest request, CancellationToken cancellationToken = default)
        {
            var stored = await refreshTokenRepository.GetByHashAsync(tokenService.HashRefreshToken(request.RefreshToken), cancellationToken);
            if (stored is { RevokedAtUtc: null })
            {
                stored.RevokedAtUtc = DateTime.UtcNow;
                await refreshTokenRepository.UpdateAsync(stored, cancellationToken);
            }
        }

        public async Task<UserResponse?> GetUserAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            var user = await userRepository.GetByIdAsync(userId, cancellationToken);
            return user is null ? null : ToUserResponse(user);
        }

        private async Task<AuthResponse> IssueTokensAsync(User user, CancellationToken cancellationToken)
        {
            // @ClaudeCode: touch here - result objects instead of tuple deconstruction
            var accessToken = tokenService.CreateAccessToken(user);
            var refreshToken = tokenService.CreateRefreshToken();
            var now = DateTime.UtcNow;

            var entity = new RefreshToken
            {
                UserId = user.Id,
                TokenHash = refreshToken.TokenHash,
                CreatedAtUtc = now,
                ExpiresAtUtc = now.AddDays(_jwt.RefreshTokenDays)
            };
            await refreshTokenRepository.AddAsync(entity, cancellationToken);

            return new AuthResponse
            {
                AccessToken = accessToken.Token,
                AccessTokenExpiresAtUtc = accessToken.ExpiresAtUtc,
                RefreshToken = refreshToken.Token,
                RefreshTokenExpiresAtUtc = entity.ExpiresAtUtc,
                User = ToUserResponse(user)
            };
        }

        private static UserResponse ToUserResponse(User user) => new()
        {
            Id = user.Id,
            UserName = user.UserName,
            DisplayName = string.IsNullOrWhiteSpace(user.DisplayName) ? user.UserName : user.DisplayName,
            Role = user.Role
        };
    }
}
