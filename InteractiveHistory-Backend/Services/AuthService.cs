using System.Security.Cryptography;
using Museum.Models;
using Museum.Models.DtoModels;
using Museum.Repositories.Interfaces;
using Museum.Services.Interfaces;

namespace Museum.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;

        public AuthService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<User?> RegisterAsync(RegisterDto registerDto)
        {
            if (await _userRepository.UsernameExistsAsync(registerDto.Username))
            {
                return null;
            }

            if (registerDto.Role != "Admin" && registerDto.Role != "Supervisor")
            {
                return null;
            }

            var salt = GenerateSalt();

            var passwordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password + salt);

            var user = new User
            {
                Username = registerDto.Username,
                PasswordHash = passwordHash,
                Salt = salt,
                Role = registerDto.Role
            };

            return await _userRepository.CreateAsync(user);
        }

        public async Task<User?> LoginAsync(LoginDto loginDto)
        {
            var user = await _userRepository.GetByUsernameAsync(loginDto.Username);

            if (user == null)
            {
                return null;
            }

            bool isPasswordValid = BCrypt.Net.BCrypt.Verify(loginDto.Password + user.Salt, user.PasswordHash);

            if (!isPasswordValid)
            {
                return null;
            }

            return user;
        }

        public async Task<User?> GetUserByIdAsync(int userId)
        {
            return await _userRepository.GetByIdAsync(userId);
        }

        private static string GenerateSalt()
        {
            byte[] saltBytes = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(saltBytes);
            }
            return Convert.ToBase64String(saltBytes);
        }
    }
}
