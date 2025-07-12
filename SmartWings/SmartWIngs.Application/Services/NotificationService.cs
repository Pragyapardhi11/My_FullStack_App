using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SmartWings.Application.DTOs;
using SmartWings.Application.Interfaces;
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

        public async Task SendBookingNotificationAsync(NotificationDto request)
        {
            var notification = new Notification
            {
                UserId = request.UserId,
                BookingId = request.BookingId
            };

            await _notificationRepo.SaveNotificationAsync(notification);
        }
    }
}
