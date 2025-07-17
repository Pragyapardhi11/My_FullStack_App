using SmartWings.Domain;
using SmartWings.Infrastructure.Contracts;
using  Microsoft.EntityFrameworkCore;
using SmartWings.Infrastructure.DataContext;
namespace SmartWings.Infrastructure.Repositories
{
    public class AdminDashboardRepository : IAdminDashboardContract
    {
        private readonly FlightDbContext _context;
        public AdminDashboardRepository(FlightDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Booking>> GetAllBookingsAsync()
        {
            return await _context.Bookings.Include(b => b.User).Include(b => b.Flight).ToListAsync();
        }
        public async Task<IEnumerable<object>> GetRevenueByFlightAndAircraftAsync()
        {
            return await _context.Flights
                .Select(f => new
                {
                    FlightNumber = f.FlightNumber,
                    AircraftModel = f.AirCraft.Model,
                    TotalSpend = f.Bookings.Sum(b => b.TotalAmount)
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<object>> GetUserCountByFlightNumberAndModelAsync()
        {
            return await _context.Flights
                .GroupBy(f => new { f.FlightNumber, f.AirCraft.Model })
                .Select(g => new
                {

                    FlightNumber = g.Key.FlightNumber,
                    
                    AircraftModel = g.Key.Model,
                    UserCount = g.SelectMany(f => f.Bookings.Select(b => b.UserId)).Count()
                })
                .ToListAsync();
        }
        public async Task<IEnumerable<object>> GetUserCountByRouteAsync()
        {
            return await _context.Flights
                .GroupBy(f => new { f.Origin, f.Destination ,f.FlightNumber})
                .Select(g => new
                {
                    
                    Route = $"{g.Key.Origin} - {g.Key.Destination}",
                    UserCount = g.SelectMany(f => f.Bookings.Select(b => b.UserId)).Distinct().Count()
                })
                .ToListAsync();
        }
    }
}