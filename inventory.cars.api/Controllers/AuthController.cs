// @ClaudeCode: touch here - JWT authentication endpoints
using System.IdentityModel.Tokens.Jwt;
using inventory.cars.api.Model.Request;
using inventory.cars.api.Model.Response;
using inventory.cars.api.Service.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace inventory.cars.api.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController(IAuthService authService) : ControllerBase
    {
        [AllowAnonymous]
        [HttpPost("login")]
        [ProducesResponseType<AuthResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login(LoginRequest request, CancellationToken cancellationToken)
        {
            var response = await authService.LoginAsync(request, cancellationToken);
            return response is null
                ? Problem(statusCode: StatusCodes.Status401Unauthorized, title: "Usuario o contraseña incorrectos.")
                : Ok(response);
        }

        [AllowAnonymous]
        [HttpPost("refresh")]
        [ProducesResponseType<AuthResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Refresh(RefreshTokenRequest request, CancellationToken cancellationToken)
        {
            var response = await authService.RefreshAsync(request, cancellationToken);
            return response is null
                ? Problem(statusCode: StatusCodes.Status401Unauthorized, title: "Refresh token inválido o expirado.")
                : Ok(response);
        }

        // Anonymous on purpose: the refresh token itself proves the session, so logout works even with an expired access token
        [AllowAnonymous]
        [HttpPost("logout")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public async Task<IActionResult> Logout(RefreshTokenRequest request, CancellationToken cancellationToken)
        {
            await authService.LogoutAsync(request, cancellationToken);
            return NoContent();
        }

        [Authorize]
        [HttpGet("me")]
        [ProducesResponseType<UserResponse>(StatusCodes.Status200OK)]
        public async Task<IActionResult> Me(CancellationToken cancellationToken)
        {
            if (!Guid.TryParse(User.FindFirst(JwtRegisteredClaimNames.Sub)?.Value, out var userId))
            {
                return Unauthorized();
            }

            var user = await authService.GetUserAsync(userId, cancellationToken);
            return user is null ? NotFound() : Ok(user);
        }
    }
}
