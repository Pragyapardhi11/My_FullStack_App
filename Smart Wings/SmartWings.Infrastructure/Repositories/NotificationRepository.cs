using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SmartWings.Domain;
using SmartWings.Infrastructure.Contracts;
using SmartWings.Infrastructure.DataContext; // Make sure this points to where your FlightDbContext exists

namespace SmartWings.Infrastructure.Repositories
{
    public class NotificationRepository : INotificationContract
    {
        private readonly FlightDbContext _context;

        public NotificationRepository(FlightDbContext context)
        {
            _context = context;
        }

        // Implements: CreateNotificationAsync
        public async Task CreateNotificationAsync(Notification notification)
        {
            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();
        }

        // Implements: GetAllNotificationsAsync
        public async Task<IEnumerable<Notification>> GetAllNotificationsAsync()
        {
            return await _context.Notifications.ToListAsync();
        }

        // Implements: GetNotificationByIdAsync
        public async Task<Notification> GetNotificationByIdAsync(Guid id)
        {
            return await _context.Notifications.FindAsync(id);
        }

        // Implements: DeleteNotificationAsync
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
