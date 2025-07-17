using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SmartWings.Application.Contracts;
using SmartWings.Application.DTO;
using SmartWings.Domain;
using SmartWings.Infrastructure.Contracts;

namespace SmartWings.Application.Services
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationContract _notificationRepo;

        public NotificationService(INotificationContract notificationRepo)
        {
            _notificationRepo = notificationRepo;
        }

        public async Task CreateNotificationAsync(Notification notification)
            => await _notificationRepo.CreateNotificationAsync(notification);

        public async Task<IEnumerable<Notification>> GetAllNotificationsAsync()
            => await _notificationRepo.GetAllNotificationsAsync();

        public async Task<Notification> GetNotificationByIdAsync(Guid id)
            => await _notificationRepo.GetNotificationByIdAsync(id);

        public async Task DeleteNotificationAsync(Guid id)
            => await _notificationRepo.DeleteNotificationAsync(id);
    }

}
