using SmartWings.Application.DTOs;
using System.Threading.Tasks;

namespace SmartWings.Application.Interfaces
{
    public interface INotificationService
    {
        Task SendNotificationAsync(NotificationDto dto);
    }
}