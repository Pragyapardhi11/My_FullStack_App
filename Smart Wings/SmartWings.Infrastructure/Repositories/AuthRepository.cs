using Microsoft.EntityFrameworkCore;
using SmartWings.Domain;
using SmartWings.Infrastructure.Contracts;
using SmartWings.Infrastructure.DataContext;
using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace SmartWings.Infrastructure.Repositories
{
    // Summary:
    // The AuthRepository class implements IAuthRepository to handle user authentication operations.
    public class AuthRepository : IAuthRepository // Repository for authentication-related operations
    {
        private readonly FlightDbContext _context; // Database context for accessing user data

        public AuthRepository(FlightDbContext context) // Constructor to initialize the repository with the database context
        {
            _context = context; // Initialize the database context
        }

        // Registers a new user by hashing the password and saving the user to the database.
        // Returns the registered user if successful.
        public async Task<User> RegisterAsync(User user, string password)
        {
            user.PasswordHash = HashPassword(password);
            user.CreatedAt = DateTime.UtcNow;
            user.IsActive = true;

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            return user;
        }

        // Logs in a user by checking the email and verifying the password hash.
        // Returns the user if the credentials are valid, otherwise returns null.
        public async Task<User> LoginAsync(string email, string password)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null || !VerifyPassword(password, user.PasswordHash))
                return null;

            return user;
        }

        // Checks if a user exists by their email address.
        // Returns true if the user exists, otherwise returns false.
        public async Task<bool> UserExistsAsync(string email)
        {
            return await _context.Users.AnyAsync(u => u.Email == email);
        }

        // Logs out a user.
        public Task LogoutAsync()
        {
            // Placeholder for logout — will be useful when JWT or session is added.
            return Task.CompletedTask;
        }

        // Resets the password for a user identified by their email address.
        // Returns true if the password was successfully reset, otherwise returns false.
        public async Task<bool> ResetPasswordAsync(string email, string newPassword)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null) return false;

            user.PasswordHash = HashPassword(newPassword);
            await _context.SaveChangesAsync();
            return true;
        }

        // Changes the password for a user identified by their email address.
        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }

        // Verifies the provided password against the stored hash.
        // Returns true if the password matches, otherwise returns false.
        // This method is used during login to check if the provided password is correct.
        private bool VerifyPassword(string password, string storedHash)
        {
            var hash = HashPassword(password);
            return hash == storedHash;
        }
    }
}