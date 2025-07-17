using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SmartWings.Domain;

namespace SmartWings.Infrastructure.Contracts
{
    public interface INotificationContract
    {
        Task CreateNotificationAsync(Notification notification);
        Task<IEnumerable<Notification>> GetAllNotificationsAsync();
        Task<Notification> GetNotificationByIdAsync(Guid id);
        Task<bool> DeleteNotificationAsync(Guid id);
    }
}
