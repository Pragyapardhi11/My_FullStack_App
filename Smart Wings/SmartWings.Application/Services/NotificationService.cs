using System;
using System.Threading.Tasks;
using SmartWings.Application.Contracts;
using SmartWings.Application.DTO;
using SmartWings.Domain;
using SmartWings.Infrastructure.Contracts; // ✅ Add this line to resolve the error

namespace SmartWings.Application.Services
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationContract _repo;

        public NotificationService(INotificationContract repo)
        {
            _repo = repo;
        }

        public async Task SendNotificationAsync(NotificationDto dto)
        {
            var notification = new Notification
            {
                UserId = dto.UserId,
                BookingId = dto.BookingId,
                Message = dto.Message,
                SentAt = DateTime.UtcNow
            };

            await _repo.SendNotificationAsync(notification);
        }
    }
}
