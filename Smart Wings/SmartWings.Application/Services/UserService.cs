using SmartWings.Application.Contracts;
using SmartWings.Application.DTO;
using SmartWings.Domain;
using SmartWings.Infrastructure.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace SmartWings.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<UserReadDto> CreateUserAsync(UserCreateDto dto)
        {
            var user = new User
            {
                UserId = Guid.NewGuid(),
                UserName = dto.UserName,
                Email = dto.Email,
                Role = dto.Role,
                PasswordHash = HashPassword(dto.Password),
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            var createdUser = await _userRepository.CreateUserAsync(user);

            return MapToReadDto(createdUser);
        }

        public async Task<UserReadDto> GetUserByIdAsync(Guid userId)
        {
            var user = await _userRepository.GetUserByIdAsync(userId);
            return user == null ? null : MapToReadDto(user);
        }

        public async Task<IEnumerable<UserReadDto>> GetAllUsersAsync()
        {
            var users = await _userRepository.GetAllUsersAsync();
            return users.Select(MapToReadDto);
        }

        public async Task<UserReadDto> UpdateUserAsync(UpdateUserDto dto)
        {
            var user = await _userRepository.GetUserByIdAsync(dto.UserId);
            if (user == null) return null;

            // Optionally validate current password
            if (!string.IsNullOrEmpty(dto.CurrentPassword))
            {
                var isValid = VerifyPassword(dto.CurrentPassword, user.PasswordHash);
                if (!isValid) return null;
            }

            user.UserName = dto.UserName;
            user.Email = dto.Email;

            if (!string.IsNullOrWhiteSpace(dto.NewPassword))
            {
                user.PasswordHash = HashPassword(dto.NewPassword);
            }

            var updatedUser = await _userRepository.UpdateUserAsync(user);
            return MapToReadDto(updatedUser);
        }

        public async Task<bool> DeleteUserAsync(Guid userId)
        {
            var user = await _userRepository.GetUserByIdAsync(userId);
            if (user == null) return false;

            user.IsActive = false; // Soft delete
            await _userRepository.UpdateUserAsync(user);
            return true;
        }

        // Helpers

        private UserReadDto MapToReadDto(User user)
        {
            return new UserReadDto
            {
                UserId = user.UserId,
                UserName = user.UserName,
                Email = user.Email,
                Role = user.Role,
                CreatedAt = user.CreatedAt,
                IsActive = user.IsActive
            };
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }

        private bool VerifyPassword(string password, string storedHash)
        {
            var hash = HashPassword(password);
            return hash == storedHash;
        }
        
        public async Task<bool> ReactivateUserAsync(UserReactivateDto dto)
        {
            var user = await _userRepository.GetUserByIdAsync(dto.UserId);
            if (user == null || user.IsActive)
                return false;

            user.IsActive = true;
            await _userRepository.UpdateUserAsync(user);
            return true;
        }
    }
}