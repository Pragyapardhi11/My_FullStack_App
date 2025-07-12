using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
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

        public int AvailableSeats { get; set; }
    }
}
