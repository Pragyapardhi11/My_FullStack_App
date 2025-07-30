using SmartWings.Application.Contracts;
using SmartWings.Application.DTO;
using SmartWings.Domain;
using SmartWings.Infrastructure.Contracts;
using System;
using System.Threading.Tasks;

namespace SmartWings.Application.Services
{
    // AuthService provides methods for user authentication and registration.
    public class AuthService : IAuthService // Interface for authentication service
    {
        private readonly IAuthRepository _authRepository; // Repository for data access

        public AuthService(IAuthRepository authRepository) // Constructor to initialize the service with the authentication repository
        {
            _authRepository = authRepository; // Initialize the authentication repository
        }

        public async Task<UserReadDto> RegisterAsync(UserRegisterDto dto) // Registers a new user with the provided details.
        {
            var user = new User
            {
                UserId = Guid.NewGuid(),
                UserName = dto.UserName,
                Email = dto.Email,
                Role = dto.Role
            };

            var createdUser = await _authRepository.RegisterAsync(user, dto.Password);

            return new UserReadDto
            {
                UserId = createdUser.UserId,
                UserName = createdUser.UserName,
                Email = createdUser.Email,
                Role = createdUser.Role,
                CreatedAt = createdUser.CreatedAt,
                IsActive = createdUser.IsActive
            };

        }

        // Logs in a user with the provided credentials.
        // Returns a UserReadDto if successful, otherwise returns null.
        // This method checks the user's email and password, and returns user details if valid.
        public async Task<UserReadDto> LoginAsync(UserLoginDto dto)
        {
            var user = await _authRepository.LoginAsync(dto.Email, dto.Password);
            if (user == null) return null;

            return new UserReadDto
            {
                UserId = user.UserId,
                UserName = user.UserName,
                Email = user.Email,
                Role = user.Role
            };
        }

        // Logs out the user.
        public async Task LogoutAsync()
        {
            await _authRepository.LogoutAsync();
        }

        // Resets the user's password by email.
        
        public async Task<bool> ResetPasswordAsync(ResetPasswordDto dto)
        {
            return await _authRepository.ResetPasswordAsync(dto.Email, dto.NewPassword);
        }

        // Checks if a user exists by their email address.
        public async Task<bool> UserExistsAsync(UserExistsDto dto)
        {
            return await _authRepository.UserExistsAsync(dto.Email);
        }
    }
}