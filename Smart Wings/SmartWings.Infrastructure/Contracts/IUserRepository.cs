using SmartWings.Domain;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmartWings.Infrastructure.Contracts
{
    public interface IUserRepository
    {
        Task<User> CreateUserAsync(User user);
        Task<User> GetUserByIdAsync(Guid userId);
        Task<User> UpdateUserAsync(User user);
        Task<bool> DeleteUserAsync(Guid userId); 
        Task<List<User>> GetAllUsersAsync();     // For Admins
        Task<bool> ReactivateUserAsync(Guid userId);
    }
}