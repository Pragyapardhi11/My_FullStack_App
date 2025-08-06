using SmartWings.Application.Contracts;
using SmartWings.Application.DTO;
using SmartWings.Domain;
using SmartWings.Infrastructure.Contracts;
using System;
using System.Threading.Tasks;

namespace SmartWings.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IAuthRepository _authRepository;

        public AuthService(IAuthRepository authRepository)
        {
            _authRepository = authRepository;
        }

        public async Task<UserReadDto> RegisterAsync(UserRegisterDto dto)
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

        public async Task LogoutAsync()
        {
            await _authRepository.LogoutAsync();
        }

        public async Task<bool> ResetPasswordAsync(ResetPasswordDto dto)
        {
            return await _authRepository.ResetPasswordAsync(dto.Email, dto.NewPassword);
        }

        public async Task<bool> UserExistsAsync(UserExistsDto dto)
        {
            return await _authRepository.UserExistsAsync(dto.Email);
        }
    }
}