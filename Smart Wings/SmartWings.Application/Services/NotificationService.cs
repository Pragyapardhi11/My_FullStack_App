using SmartWings.Application.Contracts;
using SmartWings.Domain;
using SmartWings.Infrastructure.Contracts;
using SmartWings.Infrastructure.DataContext;
using System;
using System.Net.Mail;
using System.Net;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace SmartWings.Application.Services
{
    public class NotificationService : INotificationService
    {
        private readonly INotificationRepository _notificationRepository;
        private readonly FlightDbContext _context;

        public NotificationService(INotificationRepository notificationRepository, FlightDbContext context)
        {
            _notificationRepository = notificationRepository;
            _context = context;
        }

        public async Task CreateNotificationAsync(Guid userId, Guid bookingId, string message)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserId == userId);
            if (user == null || string.IsNullOrWhiteSpace(user.Email))
            {
                Console.WriteLine("Email sending skipped: User email not found.");
                return;
            }

            var notification = new Notification
            {
                UserId = userId,
                BookingId = bookingId,
                Message = message,
                CreatedAt = DateTime.UtcNow,
                IsRead = false
            };

            await _notificationRepository.AddNotificationAsync(notification);
            await SendEmailAsync(user.Email, "SmartWings - Booking Notification", message);
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            try
            {
                var fromEmail = "pardhipragya135@gmail.com";
                var fromPassword = "your-16-digit-password";

                var mail = new MailMessage(fromEmail, to, subject, body)
                {
                    IsBodyHtml = true
                };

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
