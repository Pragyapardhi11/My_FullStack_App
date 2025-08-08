using SmartWings.Domain;
using SmartWings.Infrastructure.Contracts;
using Microsoft.EntityFrameworkCore;
using SmartWings.Infrastructure.DataContext;

namespace SmartWings.Infrastructure.Repositories
{
    // Repository implementation for admin dashboard-related operations
    public class AdminDashboardRepository : IAdminDashboardContract
    {
        private readonly FlightDbContext _context;

        // Injecting the database context through constructor
        public AdminDashboardRepository(FlightDbContext context)
        {
            _context = context;
        }

        // Retrieves all bookings including user and flight details
        public async Task<IEnumerable<Booking>> GetAllBookingsAsync()
        {
            try
            {
                return await _context.Bookings
                    .Include(b => b.User)
                    .Include(b => b.Flight)
                    .Include(b => b.Passengers) // Include passengers to access seat numbers
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetAllBookingsAsync: {ex.Message}");
                return new List<Booking>();
            }
        }


        // Retrieves bookings within a specified date range, including user and aircraft details
        public async Task<List<Booking>> GetBookingsByDateRangeAsync(DateTime start, DateTime end)
        {
            try
            {
                return await _context.Bookings
                    .Include(b => b.User)                            // Include User info
                    .Include(b => b.Flight).ThenInclude(f => f.AirCraft) // Include Flight and its Aircraft details
                    .Where(b => b.BookingDate >= start && b.BookingDate <= end) // Filter by date range
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetBookingsByDateRangeAsync: {ex.Message}");
                return new List<Booking>();
            }
        }

        // Retrieves all bookings for a specific flight number
        public async Task<List<Booking>> GetBookingsByFlightNumberAsync(string flightNumber)
        {
            try
            {
                return await _context.Bookings
                    .Include(b => b.User)                         // Include User
                    .Include(b => b.Flight)                       // Include Flight
                    .Where(b => b.Flight.FlightNumber == flightNumber) // Filter by flight number
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetBookingsByFlightNumberAsync: {ex.Message}");
                return new List<Booking>();
            }
        }

        // Calculates total revenue for a specific flight by summing up TotalAmount of bookings
        public async Task<decimal> GetRevenueByFlightNumberAsync(string flightNumber)
        {
            try
            {
                return await _context.Bookings
                    .Where(b => b.Flight.FlightNumber == flightNumber) // Filter by flight number
                    .SumAsync(b => b.TotalAmount);                     // Sum the TotalAmount
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetRevenueByFlightNumberAsync: {ex.Message}");
                return 0;
            }
        }

        // Retrieves all bookings for a specific route (origin to destination), including user and aircraft details
        public async Task<List<Booking>> GetBookingsByRouteAsync(string origin, string destination)
        {
            try
            {
                return await _context.Bookings
                    .Include(b => b.User)                            // Include User info
                    .Include(b => b.Flight).ThenInclude(f => f.AirCraft) // Include Flight and Aircraft
                    .Where(b => b.Flight.Origin == origin && b.Flight.Destination == destination) // Filter by route
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetBookingsByRouteAsync: {ex.Message}");
                return new List<Booking>();
            }
        }
    }
}
