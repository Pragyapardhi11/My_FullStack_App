using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SmartWings.Domain;
using SmartWings.Infrastructure.Contracts;
using SmartWings.Infrastructure.DBContext;

namespace SmartWings.Infrastructure.Repositories
{
    public class NotificationRepository : INotificationContract
    {
        private readonly SmartWingsDbContext _context;

        public NotificationRepository(SmartWingsDbContext context)
        {
            _context = context;
        }

        public async Task SaveNotificationAsync(Notification notification)
        {
            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();
        }
    }
}
