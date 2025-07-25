using SmartWings.Domain;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmartWings.Domain.Interfaces
{
    public interface INotificationRepository
    {
        Task AddAsync(Notification notification);
        Task<IEnumerable<Notification>> GetUserNotificationsAsync(Guid userId);
    }
}