// BookingDto.cs
namespace SmartWings.Application.DTO { 
public class BookingDto
{
    public Guid BookingId { get; set; }
    public string UserFullName { get; set; }
    public string FlightNumber { get; set; }
    public string SeatNumber { get; set; }
    public string Class { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; }
}

    // UserCountRevenueByAircraftDto.cs
    public class RevenueByFlightDto
    {
        public string FlightNumber { get; set; }
        public string AircraftModel { get; set; }
        public decimal TotalSpend { get; set; }
    }


    // UserCountByFlightDto.cs
    public class UserCountByFlightDto
{
    public string FlightNumber { get; set; }
    public string AircraftModel { get; set; }
    public int UserCount { get; set; }
}

// UserCountByRouteDto.cs
public class UserCountByRouteDto
{
    public string Route { get; set; }
    public int UserCount { get; set; }
}
    }