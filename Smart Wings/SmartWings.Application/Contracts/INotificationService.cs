using SmartWings.Domain;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmartWings.Application.Contracts
{
    public interface INotificationService
    {
        Task CreateNotificationAsync(Guid userId, Guid bookingId, string message);
        Task<IEnumerable<Notification>> GetNotificationsByUserIdAsync(Guid userId);
        Task SendEmailAsync(string to, string subject, string body);
    }
}