using SmartWings.Application.DTO;
using SmartWings.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartWings.Application.Contracts
{
    public interface IAuthService
    {
        Task<UserReadDto> RegisterAsync(UserRegisterDto dto);
        Task<UserReadDto> LoginAsync(UserLoginDto dto);
        Task LogoutAsync();
        Task<bool> ResetPasswordAsync(ResetPasswordDto dto); // using DTO now
        Task<bool> UserExistsAsync(UserExistsDto dto);       // updated to use DTO
    }
}