using System;

namespace SmartWings.Application.DTOs
{
    public class NotificationDto
    {
        // Used for creation
        public Guid BookingId { get; set; }
        public Guid UserId { get; set; }
        public string Message { get; set; }
        public string Email { get; set; }

        // Used for read
        public Guid NotificationId { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool IsRead { get; set; }
    }
}