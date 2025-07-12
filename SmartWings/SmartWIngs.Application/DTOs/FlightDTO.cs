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

        // Removed: public decimal Rate { get; set; }

        // Class-wise seat counts
        public int TotalSeats { get; set; }

        public int EconomySeats { get; set; }
        public int BusinessSeats { get; set; }
        public int FirstClassSeats { get; set; }

        public decimal EconomyPrice { get; set; }
        public decimal BusinessPrice { get; set; }
        public decimal FirstClassPrice { get; set; }

        public int AvailableSeats { get; set; }
    }
}
