using Microsoft.EntityFrameworkCore;
using SmartWings.Domain;
using SmartWings.Infrastructure.Contracts;
using SmartWings.Infrastructure.DBContext;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;

namespace SmartWings.Infrastructure.Repositories
{
    public class AdminAuthRepository : IAdminAuthContract
    {
        private readonly SmartWingsDbContext _context;
        private readonly PasswordHasher<Admin> _passwordHasher;

        public AdminAuthRepository(SmartWingsDbContext context)
        {
            _context = context;
            _passwordHasher = new PasswordHasher<Admin>();
        }
        
        public async Task<Admin> RegisterAsync(string name, string password)
        {
            // Check if admin already exists
            var existingAdmin = await _context.Admins.FirstOrDefaultAsync(a => a.AdminName == name);
            if (existingAdmin != null)
            {
                throw new Exception("Admin with this name already exists.");
            }

            // Hash password
            var hashedPassword = _passwordHasher.HashPassword(null, password);

            var admin = new Admin
            {
                AdminName = name,
                AdminPassword = hashedPassword
            };

            _context.Admins.Add(admin);
            await _context.SaveChangesAsync();

            return admin;
        }

        public async Task<Admin> LoginAsync(string name, string password)
        {
            var admin = await _context.Admins.FirstOrDefaultAsync(a => a.AdminName == name);
            if (admin == null) return null;

            var result = _passwordHasher.VerifyHashedPassword(admin, admin.AdminPassword, password);
            return result == PasswordVerificationResult.Success ? admin : null;
        }

        public async Task<bool> LogoutAsync(int adminId)
        {
            // Placeholder for logout (e.g., clear session)
            return await Task.FromResult(true);
        }

        public async Task<bool> ResetPasswordAsync(string name, string newPassword)
        {
            var admin = await _context.Admins.FirstOrDefaultAsync(a => a.AdminName == name);
            if (admin == null) return false;

            admin.AdminPassword = _passwordHasher.HashPassword(admin, newPassword);
            _context.Admins.Update(admin);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}