using System;

namespace SmartWings.Application.DTOs
{
    public class NotificationDto
    {
        public Guid BookingId { get; set; }
        public Guid UserId { get; set; }
        public string Message { get; set; }
        public string Email { get; set; }
        public Guid NotificationId { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsRead { get; set; }
    }
}
