using SmartWings.Domain;
using System.Threading.Tasks;

namespace SmartWings.Infrastructure.Contracts
{
    public interface IAdminAuthContract
    {
        Task<Admin> LoginAsync(string name, string password);
        Task<bool> LogoutAsync(int adminId);
        Task<bool> ResetPasswordAsync(string name, string newPassword);
        
        Task<Admin> RegisterAsync(string name, string password);
    }
}