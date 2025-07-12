using System;

namespace SmartWings.Application.DTOs
{
    public class FlightDTO
    {
        public int FlightId { get; set; }

        public string FlightName { get; set; }

        public string StartLocation { get; set; }

        public string Destination { get; set; }

        public DateTime Date { get; set; }

        public TimeSpan Time { get; set; }

        public decimal Rate { get; set; }

        public int TotalSeats { get; set; }

        public int AvailableSeats { get; set; }
    }
}
