using Microsoft.EntityFrameworkCore;
using SmartWings.Domain;
using SmartWings.Infrastructure.Contracts;
using SmartWings.Infrastructure.DataContext;

namespace SmartWings.Infrastructure.Repositories
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly FlightDbContext _context;

        public NotificationRepository(FlightDbContext context)
        {
            _context = context;
        }

        public async Task<Notification> CreateNotificationAsync(Notification notification)
        {
            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();
            return notification;
        }

        public async Task<IEnumerable<Notification>> GetAllNotificationsAsync()
        {
            return await _context.Notifications
                                 .Include(n => n.User)
                                 .Include(n => n.Booking)
                                 .ToListAsync();
        }

        public async Task<Notification?> GetNotificationByIdAsync(Guid id)
        {
            return await _context.Notifications
                                 .Include(n => n.User)
                                 .Include(n => n.Booking)
                                 .FirstOrDefaultAsync(n => n.NotificationId == id);
        }

        public async Task<bool> DeleteNotificationAsync(Guid id)
        {
            var notification = await _context.Notifications.FindAsync(id);
            if (notification == null)
                return false;

            _context.Notifications.Remove(notification);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
