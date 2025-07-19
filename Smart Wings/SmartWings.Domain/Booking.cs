using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartWings.Domain
{
    public class Booking
    {
        [Key]
        public Guid BookingId { get; set; }

        [ForeignKey("User")]
        public Guid UserId { get; set; }

        [ForeignKey("Flight")]
        public Guid FlightId { get; set; }

        [Required, StringLength(10)]
        public required string SeatNumber { get; set; }

        [Required, StringLength(20)]
        public string Class { get; set; }

        public DateTime BookingDate { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal TotalAmount { get; set; }

        [Required, StringLength(20)]
        public string Status { get; set; }

        [Required,StringLength(25)]
        public string BookingReferenceId { get; set; }

        public User User { get; set; }
        public Flight Flight { get; set; }
        public Payment Payment { get; set; }

        public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
    }
}
