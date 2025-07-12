using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartWings.Application.DTOs
{
    public class NotificationDto
    {
        public int UserId { get; set; }
        public int BookingId { get; set; }
        public string Message { get; set; } // Optional
    }
}
