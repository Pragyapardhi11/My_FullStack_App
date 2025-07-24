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


        public async Task<List<Booking>> GetBookingsByDateRangeAsync(DateTime start, DateTime end)
        {
            return await _context.Bookings
                .Include(b => b.User)
                .Include(b => b.Flight).ThenInclude(f => f.AirCraft)
                .Where(b => b.BookingDate >= start && b.BookingDate <= end)
                .ToListAsync();
        }
        public async Task<List<Booking>> GetBookingsByFlightNumberAsync(string flightNumber)
        {
            return await _context.Bookings
                .Include(b => b.User)
                .Include(b => b.Flight)
                .Where(b => b.Flight.FlightNumber == flightNumber)
                .ToListAsync();
        }
        public async Task<decimal> GetRevenueByFlightNumberAsync(string flightNumber)
        {
            return await _context.Bookings
                .Where(b => b.Flight.FlightNumber == flightNumber)
                .SumAsync(b => b.TotalAmount);
        }
        public async Task<List<Booking>> GetBookingsByRouteAsync(string origin, string destination)
        {
            return await _context.Bookings
                .Include(b => b.User)
                .Include(b => b.Flight).ThenInclude(f => f.AirCraft)
                .Where(b => b.Flight.Origin == origin && b.Flight.Destination == destination)
                .ToListAsync();
        }
    }
}