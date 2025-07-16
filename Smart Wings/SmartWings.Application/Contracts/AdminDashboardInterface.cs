using SmartWings.Application.DTO;
using Microsoft.EntityFrameworkCore;

namespace SmartWings.Application.Contracts
{
    public interface AdminDashboardInterface
    {
        Task<IEnumerable<BookingDto>> GetAllBookingsAsync();
        Task<IEnumerable<RevenueByFlightDto>> GetUserCountAndRevenueByAircraftModelAsync();
        Task<IEnumerable<UserCountByFlightDto>> GetUserCountByFlightNumberAndModelAsync();
        Task<IEnumerable<UserCountByRouteDto>> GetUserCountByRouteAsync();
    }
}