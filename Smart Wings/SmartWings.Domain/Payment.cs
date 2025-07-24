using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartWings.Domain
{
    public class Payment
    {
        [Key]
        public Guid PaymentId { get; set; }

        [ForeignKey("Booking")]
        public Guid BookingId { get; set; }

        public decimal Amount { get; set; }

        [Required]
        public required string PaymentMethod { get; set; }   // Add this

        public DateTime PaymentDate { get; set; }

        public required string Status { get; set; }          // Add this

        public Booking? Booking { get; set; }
    }


}
