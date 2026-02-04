using Museum.Models;
using Museum.Models.DtoModels;

namespace Museum.Services.Interfaces
{
    public interface IAuthService
    {
        Task<User?> RegisterAsync(RegisterDto registerDto);
        Task<User?> LoginAsync(LoginDto loginDto);
        Task<User?> GetUserByIdAsync(int userId);
        Task<bool> LogoutAsync();
    }
}
