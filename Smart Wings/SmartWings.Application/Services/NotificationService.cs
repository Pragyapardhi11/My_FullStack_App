using System;
using System.Net.Mail;
using System.Threading.Tasks;
using SmartWings.Application.DTOs;
using SmartWings.Application.Contracts;
using SmartWings.Domain;
using SmartWings.Infrastructure.Contracts;
using SmartWings.Infrastructure.Repositories;
using SmartWings.Infrastructure;


namespace SmartWings.Application.Services
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _notificationRepository;

        public NotificationService(INotificationRepository notificationRepository)
        {
            _notificationRepository = notificationRepository;
        }

        public async Task CreateNotificationAsync(Guid userId, Guid bookingId, string message)
        {
            var notification = new Notification
            {
                UserId = userId,
                BookingId = bookingId,
                Message = message
            };

            await _notificationRepository.AddNotificationAsync(notification);
        }
        public async Task<IEnumerable<Notification>> GetNotificationsByUserIdAsync(Guid userId)
        {
            return await _notificationRepository.GetNotificationsByUserIdAsync(userId);
        }

    }
}