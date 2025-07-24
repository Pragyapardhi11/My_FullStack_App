using SmartWings.Domain;

namespace SmartWings.Infrastructure.Contracts
{
    public interface IAdminDashboardContract
    {
        Task<IEnumerable<Booking>> GetAllBookingsAsync();
        Task<List<Booking>> GetBookingsByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<List<Booking>> GetBookingsByFlightNumberAsync(string flightNumber);
        Task<decimal> GetRevenueByFlightNumberAsync(string flightNumber);
        Task<List<Booking>> GetBookingsByRouteAsync(string origin, string destination);
    }
}

