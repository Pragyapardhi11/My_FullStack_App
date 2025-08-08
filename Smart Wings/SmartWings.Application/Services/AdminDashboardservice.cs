using Microsoft.EntityFrameworkCore;
using SmartWings.Application.Contracts;
using SmartWings.Application.DTO;
using SmartWings.Domain;
using SmartWings.Infrastructure.Contracts;
namespace SmartWings.Application.Services
{
    public class AdminDashboardService : IAdminDashboardService
    {
        private readonly IAdminDashboardContract _contract;
        public AdminDashboardService(IAdminDashboardContract contract)
        {
            _contract = contract;
        }

        public async Task<IEnumerable<DashboardBookingDto>> GetAllBookingsAsync()
        {
            var bookings = await _contract.GetAllBookingsAsync();
            return bookings.Select(b => new DashboardBookingDto
            {
                BookingId = b.BookingId,
                UserFullName = b.User.UserName,
                FlightNumber = b.Flight.FlightNumber,
                SeatNumbers = string.Join(", ", b.Passengers.Select(p => p.SeatNumber)),
                PassengerDetails = string.Join(", ", b.Passengers.Select(p => $"{p.FullName} ({p.SeatNumber})")),
                Class = b.Class,
                TotalAmount = b.TotalAmount,
                Status = b.Status
            });

        }
        public async Task<List<DashBoardBookingDetailDto>> GetBookingsByDateRangeAsync(DateTime start, DateTime end)
        {
            var bookings = await _contract.GetBookingsByDateRangeAsync(start, end);
            return bookings.Select(MapToDto).ToList();
        }
        public async Task<List<DashBoardBookingDetailDto>> GetUsersByFlightAsync(string flightNumber)
        {
            var bookings = await _contract.GetBookingsByFlightNumberAsync(flightNumber);
            return bookings.Select(MapToDto).ToList();
        }
        public async Task<decimal> GetRevenueByFlightAsync(string flightNumber)
        {
            return await _contract.GetRevenueByFlightNumberAsync(flightNumber);
        }
        public async Task<List<DashBoardBookingDetailDto>> GetBookingsByRouteAsync(string origin, string destination)
        {
            var bookings = await _contract.GetBookingsByRouteAsync(origin, destination);
            return bookings.Select(MapToDto).ToList();
        }

        private DashBoardBookingDetailDto MapToDto(Booking booking) => new()
        {
            BookingId = booking.BookingId,
            FlightNumber = booking.Flight.FlightNumber,
            UserName = booking.User.UserName,
            Origin = booking.Flight.Origin,
            Destination = booking.Flight.Destination,
            AircraftModel = booking.Flight.AirCraft?.Model,
            TotalAmount = booking.TotalAmount,
            BookingDate = booking.BookingDate
        };


    }
}
