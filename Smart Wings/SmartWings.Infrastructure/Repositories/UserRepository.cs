using Microsoft.EntityFrameworkCore;
using SmartWings.Domain;
using SmartWings.Infrastructure.Contracts;
using SmartWings.Infrastructure.DataContext;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmartWings.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly FlightDbContext _context;

        public UserRepository(FlightDbContext context)
        {
            _context = context;
        }

        public async Task<User> CreateUserAsync(User user)
        {
            user.UserId = Guid.NewGuid(); // Ensure a new UserId is generated
            user.IsActive = true; // Set the user as active by default

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();
            return user;
        }
        public async Task<User> GetUserByIdAsync(Guid userId)
        {
            return await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId && u.IsActive);
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            return await _context.Users
                .Where(u => u.IsActive)
                .ToListAsync();
        }

        public async Task<User> UpdateUserAsync(User updatedUser)
        {
            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.UserId == updatedUser.UserId);

            if (existingUser == null || !existingUser.IsActive)
                return null;

            // Update fields
            existingUser.FullName = updatedUser.FullName;
            existingUser.Email = updatedUser.Email;
            existingUser.Role = updatedUser.Role;
            existingUser.PasswordHash = updatedUser.PasswordHash ?? existingUser.PasswordHash;

            await _context.SaveChangesAsync();
            return existingUser;
        }

        public async Task<bool> DeleteUserAsync(Guid userId)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
            if (user == null)
                return false;
            
            user.IsActive = false;
            await _context.SaveChangesAsync();
            return true;
        }
        
        public async Task<bool> ReactivateUserAsync(Guid userId)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
            if (user == null || user.IsActive) return false;

            user.IsActive = true;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}