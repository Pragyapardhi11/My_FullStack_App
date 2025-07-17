using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SmartWings.Application.DTO;
using SmartWings.Domain;

namespace SmartWings.Application.Contracts
{
    public interface INotificationService
    {
        Task CreateNotificationAsync(Notification notification);
        Task<IEnumerable<Notification>> GetAllNotificationsAsync();
        Task<Notification> GetNotificationByIdAsync(Guid id);
        Task DeleteNotificationAsync(Guid id);
    }
}

