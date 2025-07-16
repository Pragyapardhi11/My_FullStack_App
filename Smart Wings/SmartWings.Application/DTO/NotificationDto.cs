using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartWings.Application.DTO
{
    public class NotificationDto
    {
        public Guid UserId { get; set; }
        public Guid BookingId { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}
