using SmartWings.Application.DTO;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmartWings.Application.Contracts
{
    public interface IUserService
    {
        Task<UserReadDto> CreateUserAsync(UserCreateDto dto);
        
        Task<UserReadDto> GetUserByIdAsync(Guid userId);
        
        Task<IEnumerable<UserReadDto>> GetAllUsersAsync();
        
        Task<UserReadDto> UpdateUserAsync(UpdateUserDto dto);
        
        Task<bool> DeleteUserAsync(Guid userId);
        Task<bool> ReactivateUserAsync(UserReactivateDto dto);
        
    }
}