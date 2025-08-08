using SmartWings.Application.DTO;
using Microsoft.EntityFrameworkCore;

namespace SmartWings.Application.Contracts
{
    public interface IAdminDashboardService
    {
       
        Task<IEnumerable<DashboardBookingDto>> GetAllBookingsAsync();
        Task<List<DashBoardBookingDetailDto>> GetBookingsByDateRangeAsync(DateTime start, DateTime end);
        Task<List<DashBoardBookingDetailDto>> GetUsersByFlightAsync(string flightNumber);
        Task<decimal> GetRevenueByFlightAsync(string flightNumber);
        Task<List<DashBoardBookingDetailDto>> GetBookingsByRouteAsync(string origin, string destination);
    }
}