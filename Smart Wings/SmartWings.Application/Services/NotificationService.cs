using SmartWings.Application.Contracts;
using SmartWings.Application.DTOs;
using SmartWings.Domain;
using SmartWings.Infrastructure.Contracts;
using System;
using System.Net.Mail;
using System.Threading.Tasks;

namespace SmartWings.Application.Services
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _notificationRepository;

        public NotificationService(INotificationRepository notificationRepository)
        {
            _notificationRepository = notificationRepository;
        }

        public async Task CreateNotificationAsync(Guid userId, Guid bookingId, string message, string email)
        {
            var notification = new Notification
            {
                UserId = userId,
                BookingId = bookingId,
                Message = message,
                CreatedAt = DateTime.UtcNow,
                IsRead = false
            };

            await _notificationRepository.AddNotificationAsync(notification);

            // Mandatory Email Sending
            SendEmail(email, "SmartWings - Booking Notification", message);
        }

        private void SendEmail(string to, string subject, string body)
        {
            try
            {
                var mail = new MailMessage("noreply@smartwings.com", to, subject, body);
                var smtpClient = new SmtpClient("smtp.gmail.com", 587)
                {
                    Credentials = new System.Net.NetworkCredential("your-email@gmail.com", "your-app-password"),
                    EnableSsl = true
                };
                smtpClient.Send(mail);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Email failed: {ex.Message}");
            }
        }

        public async Task<IEnumerable<Notification>> GetNotificationsByUserIdAsync(Guid userId)
        {
            return await _notificationRepository.GetNotificationsByUserIdAsync(userId);
        }
    }
}

