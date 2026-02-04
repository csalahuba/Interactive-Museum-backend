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

            var accessMinutes = int.Parse(_configuration["JwtSettings:AccessTokenExpirationMinutes"] ?? "15");
            var refreshDays = int.Parse(_configuration["JwtSettings:RefreshTokenExpirationDays"] ?? "7");

            SetTokenCookies(accessToken, refreshToken, accessMinutes, refreshDays);

            return Ok(new AuthResponseDto
            {
                Username = user.Username,
                Role = user.Role,
                Message = "Login successful"
            });
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh()
        {
            var refreshToken = Request.Cookies["refreshToken"];

            if (string.IsNullOrEmpty(refreshToken))
            {
                return Unauthorized(new { message = "Refresh token not found" });
            }

            var principal = _jwtTokenService.ValidateToken(refreshToken);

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

            var accessMinutes = int.Parse(_configuration["JwtSettings:AccessTokenExpirationMinutes"] ?? "15");

            SetAccessTokenCookie(newAccessToken, accessMinutes);

            return Ok(new { message = "Token refreshed successfully" });
        }

        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            await _authService.LogoutAsync();

            Response.Cookies.Delete("accessToken");
            Response.Cookies.Delete("refreshToken");

            return Ok(new { message = "Logged out successfully" });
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

        private void SetTokenCookies(string accessToken, string refreshToken, int accessMinutes, int refreshDays)
        {
            SetAccessTokenCookie(accessToken, accessMinutes);
            SetRefreshTokenCookie(refreshToken, refreshDays);
        }

        private void SetAccessTokenCookie(string accessToken, int accessMinutes)
        {
            
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = false,
                SameSite = SameSiteMode.Lax,
                Expires = DateTime.UtcNow.AddMinutes(accessMinutes),
                Path = "/"
            };

            Response.Cookies.Append("accessToken", accessToken, cookieOptions);
        }

        private void SetRefreshTokenCookie(string refreshToken, int expirationDays)
        {
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = false,
                SameSite = SameSiteMode.Lax,
                Expires = DateTime.UtcNow.AddDays(expirationDays),
                Path = "/"
            };

            Response.Cookies.Append("refreshToken", refreshToken, cookieOptions);
        }
    }
}
