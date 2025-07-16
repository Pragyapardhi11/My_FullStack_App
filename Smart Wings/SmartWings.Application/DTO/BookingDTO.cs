using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartWings.Application.DTO
{
    public class BookingRequestDto
    {
        public Guid UserId { get; set; }
        public Guid FlightId { get; set; }
        public string SeatNumber { get; set; }
        public string TravelClass { get; set; }
    }

    public class BookingDetailsDto
    {
        public Guid BookingId { get; set; }
        public string FlightNumber { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public DateTime BookingDate { get; set; }
        public string SeatNumber { get; set; }
        public string TravelClass { get; set; }
        public string Status { get; set; }
    }
}
