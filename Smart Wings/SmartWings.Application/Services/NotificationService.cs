using SmartWings.Application.Contracts;
using SmartWings.Application.DTOs;
using SmartWings.Domain;
using SmartWings.Infrastructure.Contracts;
using System;
using System.Net.Mail;
using System.Net;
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

            // Send email with proper SMTP credentials
            await SendEmailAsync(email, "SmartWings - Booking Notification", message);
        }

        private async Task SendEmailAsync(string to, string subject, string body)
        {
            try
            {
                var fromEmail = "your-email@gmail.com";
                var fromPassword = "your-app-password"; // App password or secure credential

                var mail = new MailMessage(fromEmail, to, subject, body);
                mail.IsBodyHtml = true;

                var smtpClient = new SmtpClient("smtp.gmail.com", 587)
                {
                    Credentials = new NetworkCredential(fromEmail, fromPassword),
                    EnableSsl = true
                };

                await smtpClient.SendMailAsync(mail);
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