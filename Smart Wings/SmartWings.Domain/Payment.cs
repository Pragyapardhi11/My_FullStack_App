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

        [Required]
        public Guid BookingId { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal Amount { get; set; }

        [Required]
        [MaxLength(50)]
        public required string PaymentMethod { get; set; }

        [Required]
        [MaxLength(20)]
        public required string PaymentStatus { get; set; }

        public DateTime PaymentDate { get; set; }

        [ForeignKey("BookingId")]
        public  Booking? Booking { get; set; }
    }

}
