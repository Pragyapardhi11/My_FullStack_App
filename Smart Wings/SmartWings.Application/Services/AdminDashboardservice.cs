using SmartWings.Application.DTO;
using SmartWings.Application.Contracts;
using SmartWings.Infrastructure.Contracts;
using Microsoft.EntityFrameworkCore;

namespace SmartWings.Application.Services
{
    public class AdminDashboardservice: AdminDashboardInterface
    {
        private readonly IAdminDashboardContract _contract;
        public AdminDashboardservice(IAdminDashboardContract contract)
        {
            _contract = contract;
        }

        public async Task<IEnumerable<BookingDto>> GetAllBookingsAsync()
        {
            var bookings = await _contract.GetAllBookingsAsync();
            return bookings.Select(b => new BookingDto
            {
                BookingId = b.BookingId,
                UserFullName = b.User.FullName,
                FlightNumber = b.Flight.FlightNumber,
                SeatNumber = b.SeatNumber,
                Class = b.Class,
                TotalAmount = b.Payment?.Amount ?? 0,
                Status = b.Status
            });
        }
        public async Task<IEnumerable<RevenueByFlightDto>> GetUserCountAndRevenueByAircraftModelAsync()
        {
            var data = await _contract.GetRevenueByFlightAndAircraftAsync(); 
            return data.Select(d => new RevenueByFlightDto
            {
                FlightNumber = (string)d.GetType().GetProperty("FlightNumber").GetValue(d),
                AircraftModel = (string)d.GetType().GetProperty("AircraftModel").GetValue(d),
                TotalSpend = (decimal)d.GetType().GetProperty("TotalSpend").GetValue(d)
            });
        }

        public async Task<IEnumerable<UserCountByFlightDto>> GetUserCountByFlightNumberAndModelAsync()
        {
            var data = await _contract.GetUserCountByFlightNumberAndModelAsync();
            return data.Select(d => new UserCountByFlightDto
            {
                FlightNumber = (string)d.GetType().GetProperty("FlightNumber").GetValue(d),
                AircraftModel = (string)d.GetType().GetProperty("AircraftModel").GetValue(d),
                UserCount = (int)d.GetType().GetProperty("UserCount").GetValue(d)
            });
        }

        public async Task<IEnumerable<UserCountByRouteDto>> GetUserCountByRouteAsync()
        {
            var data = await _contract.GetUserCountByRouteAsync();
            return data.Select(d => new UserCountByRouteDto
            {
                Route = (string)d.GetType().GetProperty("Route").GetValue(d),
                UserCount = (int)d.GetType().GetProperty("UserCount").GetValue(d)
            });
        }

    }
}
