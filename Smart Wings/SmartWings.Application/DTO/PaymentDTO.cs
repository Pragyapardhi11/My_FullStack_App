using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartWings.Application.DTO
{
    public class PaymentRequestDto
    {
        public Guid BookingId { get; set; }
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; }
    }

    public class PaymentResultDto
    {
        public Guid PaymentId { get; set; }
        public Guid BookingId { get; set; }     // Add
        public decimal Amount { get; set; }     // Add
        public string PaymentMethod { get; set; }  // Add
        public string Status { get; set; }      // Add
        public DateTime PaymentDate { get; set; }  // Optional but useful
    }
}
