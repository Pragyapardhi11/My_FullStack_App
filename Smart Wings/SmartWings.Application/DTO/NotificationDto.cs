using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartWings.Application.DTO
{
    public class NotificationDto
    {
        public Guid Id { get; set; }                 
        public Guid UserId { get; set; }             
        public Guid BookingId { get; set; }          
        public string Message { get; set; } = string.Empty; 
        public DateTime CreatedAt { get; set; }      
        public bool IsRead { get; set; }             
    }
}
