using SmartWings.Application.Contracts;
using SmartWings.Application.DTO;
using SmartWings.Domain;
using SmartWings.Infrastructure.Contracts;
using SmartWings.Infrastructure.Repositories;

namespace SmartWings.Application.Services
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _notificationRepository;
        private readonly IBookingRepository _bookingRepository;

        public NotificationService(INotificationRepository notificationRepository, IBookingRepository bookingRepository)
        {
            _notificationRepository = notificationRepository;
            _bookingRepository = bookingRepository;
        }

        public async Task<NotificationReadDto> CreateNotificationAsync(NotificationCreateDto dto)
        {
            var notification = new Notification
            {
                NotificationId = Guid.NewGuid(),
                BookingId = dto.BookingId,
                UserId = dto.UserId,
                Message = dto.Message,
                CreatedAt = DateTime.UtcNow,
                IsRead = false
            };

            var saved = await _notificationRepository.CreateNotificationAsync(notification);
            return MapToReadDto(saved);
        }

        public async Task<IEnumerable<NotificationReadDto>> GetAllNotificationsAsync()
        {
            var notifications = await _notificationRepository.GetAllNotificationsAsync();
            return notifications.Select(MapToReadDto);
        }

        public async Task<NotificationReadDto?> GetNotificationByIdAsync(Guid id)
        {
            var notification = await _notificationRepository.GetNotificationByIdAsync(id);
            return notification == null ? null : MapToReadDto(notification);
        }

        public async Task<bool> DeleteNotificationAsync(Guid id)
        {
            return await _notificationRepository.DeleteNotificationAsync(id);
        }

        private NotificationReadDto MapToReadDto(Notification notification)
        {
            return new NotificationReadDto
            {
                NotificationId = notification.NotificationId,
                BookingId = notification.BookingId,
                UserId = notification.UserId,
                Message = notification.Message,
                CreatedAt = notification.CreatedAt,
                IsRead = notification.IsRead
            };
        }
    }
}
