using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartWings.Application.DTOs
{
    public class PaymentRequestDto
    {
        public int BookingId { get; set; }
        public string PaymentMethod { get; set; } // Optional field for method
    }
}
