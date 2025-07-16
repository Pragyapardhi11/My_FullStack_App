using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartWings.Domain
{
    public class Flight
    {
        [Key]
        public Guid FlightId { get; set; }

        [Required]  
        [StringLength(50)]
        public string FlightNumber { get; set; }

        [Required, StringLength(100)]
        public string Origin { get; set; }

        [Required, StringLength(100)]
        public string Destination { get; set; }

        public DateTime DepartureTime { get; set; }

        public DateTime ArrivalTime { get; set; }

        [ForeignKey("AirCraft")]
        public Guid AircraftId { get; set; }

        [Required, StringLength(20)]
        public string Status { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal PriceEconomy { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal PriceBusiness { get; set; }

        public AirCraft AirCraft { get; set; }

        public ICollection<Seat> Seats { get; set; }
        public ICollection<Booking> Bookings { get; set; }
    }
}
