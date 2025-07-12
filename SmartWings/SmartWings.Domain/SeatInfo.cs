using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace SmartWings.Domain
{
    [Owned]
    public class SeatInfo
    {
        [Required]
        public int TotalSeats { get; set; }

        public int EconomySeats { get; set; }
        public int BusinessSeats { get; set; }
        public int FirstClassSeats { get; set; }

        public int AvailableSeats { get; set; }

        [Precision(10, 2)]
        public decimal EconomyPrice { get; set; }

        [Precision(10, 2)]
        public decimal BusinessPrice { get; set; }

        [Precision(10, 2)]
        public decimal FirstClassPrice { get; set; }
    }
}
