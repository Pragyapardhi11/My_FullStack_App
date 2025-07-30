using SmartWings.Domain;
using System;
using System.Threading.Tasks;

namespace SmartWings.Infrastructure.Contracts
{
    public interface IAuthRepository
    {
        Task<User> RegisterAsync(User user, string password); // Register a new user with a hashed password
        Task<User> LoginAsync(string email, string password); // Log in a user by verifying email and password
        Task<bool> UserExistsAsync(string email); // Check if a user exists by email
        Task LogoutAsync(); // Log out a user (placeholder for future implementation)
        Task<bool> ResetPasswordAsync(string email, string newPassword); // Reset a user's password by email (later)
    }
}