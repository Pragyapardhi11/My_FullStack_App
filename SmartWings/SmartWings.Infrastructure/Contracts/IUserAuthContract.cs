using SmartWings.Domain;
using System.Threading.Tasks;

namespace SmartWings.Infrastructure.Contracts
{
    public interface IUserAuthContract
    {
        Task<bool> RegisterAsync(string userName, string email, string password);
        Task<User> LoginAsync(string email, string password);
        Task<bool> LogoutAsync(int userId);
        Task<bool> ResetPasswordAsync(string email, string newPassword);
    }
}