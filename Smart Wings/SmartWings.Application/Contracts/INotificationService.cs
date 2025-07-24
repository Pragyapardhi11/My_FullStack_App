using SmartWings.Application.DTO;

namespace SmartWings.Application.Contracts
{
    public interface INotificationService
    {
        Task<NotificationReadDto> CreateNotificationAsync(NotificationCreateDto dto);
        Task<IEnumerable<NotificationReadDto>> GetAllNotificationsAsync();
        Task<NotificationReadDto?> GetNotificationByIdAsync(Guid id);
        Task<bool> DeleteNotificationAsync(Guid id);
    }
}
