namespace SmartWings.Application.DTO
{
    public class DashboardBookingDetailsDto
    {
        public Guid BookingId { get; set; }
        public Guid FlightId { get; set; }
        public string FlightNumber { get; set; } = string.Empty;
        public string Origin { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public DateTime DepartureTime { get; set; }  // Add this property
        public DateTime BookingDate { get; set; }
        public Guid UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public decimal Price { get; set; }
    }
}
