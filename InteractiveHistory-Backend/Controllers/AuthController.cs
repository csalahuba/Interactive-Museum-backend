using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Museum.Models.DtoModels;
using Museum.Services.Interfaces;
using System.Security.Claims;

namespace Museum.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IJwtTokenService _jwtTokenService;
        private readonly IConfiguration _configuration;

        public AuthController(IAuthService authService, IJwtTokenService jwtTokenService, IConfiguration configuration)
        {
            _authService = authService;
            _jwtTokenService = jwtTokenService;
            _configuration = configuration;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto registerDto)
        {
            var user = await _authService.RegisterAsync(registerDto);

            if (user == null)
            {
                return BadRequest(new { message = "Username already exists or invalid role. Role must be 'Admin' or 'Supervisor'." });
            }

            return Ok(new AuthResponseDto
            {
                Username = user.Username,
                Role = user.Role,
                Message = "User registered successfully"
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
        {
            var user = await _authService.LoginAsync(loginDto);

            if (user == null)
            {
                return Unauthorized(new { message = "Invalid username or password" });
            }

            var accessToken = _jwtTokenService.GenerateAccessToken(user.Id, user.Username, user.Role);
            var refreshToken = _jwtTokenService.GenerateRefreshToken(user.Id);

            return Ok(new AuthResponseDto
            {
                Username = user.Username,
                Role = user.Role,
                Message = "Login successful",
                AccessToken = accessToken,
                RefreshToken = refreshToken
            });
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenDto refreshTokenDto)
        {
            if (string.IsNullOrEmpty(refreshTokenDto.RefreshToken))
            {
                return Unauthorized(new { message = "Refresh token not found" });
            }

            var principal = _jwtTokenService.ValidateToken(refreshTokenDto.RefreshToken);

            if (principal == null)
            {
                return Unauthorized(new { message = "Invalid or expired refresh token" });
            }

            var userIdClaim = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int userId))
            {
                return Unauthorized(new { message = "Invalid token claims" });
            }

            var user = await _authService.GetUserByIdAsync(userId);

            if (user == null)
            {
                return Unauthorized(new { message = "User not found" });
            }

            var newAccessToken = _jwtTokenService.GenerateAccessToken(user.Id, user.Username, user.Role);
            var newRefreshToken = _jwtTokenService.GenerateRefreshToken(user.Id);

            return Ok(new AuthResponseDto
            {
                Username = user.Username,
                Role = user.Role,
                Message = "Token refreshed successfully",
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken
            });
        }

        [HttpGet("me")]
        [Authorize]
        public IActionResult GetCurrentUser()
        {
            var username = User.FindFirst(ClaimTypes.Name)?.Value;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            return Ok(new
            {
                userId,
                username,
                role
            });
        }
    }
}
