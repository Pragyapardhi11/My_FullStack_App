using System;
using System.Net.Mail;
using System.Threading.Tasks;
using SmartWings.Application.DTOs;
using SmartWings.Application.Interfaces;
using SmartWings.Domain;
using SmartWings.Domain.Interfaces;

namespace SmartWings.Application.Services
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _notificationRepository;

        public NotificationService(INotificationRepository notificationRepository)
        {
            _notificationRepository = notificationRepository;
        }

        public async Task SendNotificationAsync(NotificationDto dto)
        {
            var notification = new Notification
            {
                UserId = dto.UserId,
                BookingId = dto.BookingId,
                Message = dto.Message,
                CreatedAt = DateTime.UtcNow,
                IsRead = false
            };

            await _notificationRepository.AddAsync(notification);

            // Optional: Send Email
            SendEmail(dto.Email, "SmartWings - Booking Update", dto.Message);
        }

        private void SendEmail(string to, string subject, string body)
        {
            try
            {
                var message = new MailMessage("noreply@smartwings.com", to, subject, body);
                var client = new SmtpClient("smtp.gmail.com", 587)
                {
                    Credentials = new System.Net.NetworkCredential("your-email@gmail.com", "your-app-password"),
                    EnableSsl = true
                };
                client.Send(message);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Email failed: {ex.Message}");
            }
        }
    }
}