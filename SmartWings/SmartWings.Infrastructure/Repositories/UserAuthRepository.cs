using Microsoft.EntityFrameworkCore;
using SmartWings.Domain;
using SmartWings.Infrastructure.Contracts;
using SmartWings.Infrastructure.DBContext;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace SmartWings.Infrastructure.Repositories
{
    public class UserAuthRepository : IUserAuthContract
    {
        private readonly SmartWingsDbContext _context;
        private readonly PasswordHasher<User> _passwordHasher;

        public UserAuthRepository(SmartWingsDbContext context)
        {
            _context = context;
            _passwordHasher = new PasswordHasher<User>();
        }

        public async Task<bool> RegisterAsync(string userName, string email, string password)
        {
            if (await _context.Users.AnyAsync(u => u.UserEmail == email))
                return false; // already exists

            var user = new User
            {
                UserName = userName,
                UserEmail = email
            };

            user.UserPassword = _passwordHasher.HashPassword(user, password);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<User> LoginAsync(string email, string password)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserEmail == email);
            if (user == null) return null;

            var result = _passwordHasher.VerifyHashedPassword(user, user.UserPassword, password);
            return result == PasswordVerificationResult.Success ? user : null;
        }

        public async Task<bool> LogoutAsync(int userId)
        {
            // Placeholder for logout logic (e.g., JWT token revocation)
            return await Task.FromResult(true);
        }

        public async Task<bool> ResetPasswordAsync(string email, string newPassword)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserEmail == email);
            if (user == null) return false;

            user.UserPassword = _passwordHasher.HashPassword(user, newPassword);
            _context.Users.Update(user);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}