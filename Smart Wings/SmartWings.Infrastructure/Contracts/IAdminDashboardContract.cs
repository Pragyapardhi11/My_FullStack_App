using SmartWings.Domain;

namespace SmartWings.Infrastructure.Contracts
{
    public interface IAdminDashboardContract
    {
        Task <IEnumerable<Booking>> GetAllBookingsAsync();
        Task<IEnumerable<object>> GetRevenueByFlightAndAircraftAsync();
        Task<IEnumerable<object>> GetUserCountByFlightNumberAndModelAsync();
        Task<IEnumerable<object>> GetUserCountByRouteAsync();
    }
}

