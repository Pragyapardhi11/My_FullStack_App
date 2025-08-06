
namespace SmartWings.Application.DTO
{
    public class DashBoardBookingDetailDto
    {
        public Guid BookingId { get; set; }
        public string FlightNumber { get; set; }
        public string UserName { get; set; }
        public string Origin { get; set; }
        public string Destination { get; set; }
        public string AircraftModel { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime BookingDate { get; set; }
    }

}