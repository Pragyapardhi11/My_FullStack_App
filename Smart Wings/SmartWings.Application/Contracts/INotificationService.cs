using SmartWings.Application.DTOs;
using SmartWings.Domain;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmartWings.Application.Contracts
{
    public interface INotificationService
    {
        Task CreateNotificationAsync(Guid userId, Guid bookingId, string message, string email);
        Task<IEnumerable<Notification>> GetNotificationsByUserIdAsync(Guid userId);
    }
}
