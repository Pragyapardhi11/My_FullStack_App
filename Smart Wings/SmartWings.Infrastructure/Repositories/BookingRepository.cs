using Microsoft.EntityFrameworkCore;
using SmartWings.Domain;
using SmartWings.Infrastructure.Contracts;
using SmartWings.Infrastructure.DataContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SmartWings.Infrastructure.Repositories
{
    public class BookingRepository : IBookingRepository
    {

        private readonly FlightDbContext _context;
        public BookingRepository(FlightDbContext context)
        {
            _context = context;
        }
        public async Task<IEnumerable<Flight>> SearchFlightsAsync(string origin, string destination, DateTime date)
        {
            return await _context.Flights
                .Where(f => f.Origin == origin && f.Destination == destination && f.DepartureTime.Date == date.Date)
                .ToListAsync();
        }

        public async Task<Flight> GetFlightDetailsAsync(Guid flightId)
        {
            return await _context.Flights
                .Include(f => f.AirCraft)     // Loads associated aircraft details
                .Include(f => f.Seats)        // Optionally loads seat layout for this flight
                .FirstOrDefaultAsync(f => f.FlightId == flightId);
        }


        public async Task<Booking> BookFlightAsync(Guid userId, Guid flightId, string seatNumber, string travelClass)
        {
            var booking = new Booking
            {
                UserId = userId,
                FlightId = flightId,
                SeatNumber = seatNumber,
                Class = travelClass,
                BookingDate = DateTime.UtcNow,
                Status = "Confirmed"
            };

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            return booking;
        }

        public async Task<Booking> GetBookingDetailsAsync(Guid bookingId)
        {
            return await _context.Bookings
                .Include(b => b.Flight)
                .Include(b => b.User)
                .FirstOrDefaultAsync(b => b.BookingId == bookingId);
        }


        public async Task<IEnumerable<Booking>> GetUserBookingHistoryAsync(Guid userId)
        {
            return await _context.Bookings
                .Include(b => b.Flight)
                .Where(b => b.UserId == userId)
                .OrderByDescending(b => b.BookingDate)
                .ToListAsync();
        }


        //Doesn’t touch the database—just returns the string.
        public Task<string> GenerateReferenceAsync(Guid bookingId)
        {
            return Task.FromResult($"BK-{bookingId}-{DateTime.UtcNow:yyyyMMddHHmmss}");
        }


        public async Task<bool> RescheduleBookingAsync(Guid bookingId, Guid newFlightId, string newSeatNumber, string newClass)
        {
            var booking = await _context.Bookings.FindAsync(bookingId);
            if (booking == null) return false;

            booking.FlightId = newFlightId;
            booking.SeatNumber = newSeatNumber;
            booking.Class = newClass;
            booking.Status = "Rescheduled";

            _context.Bookings.Update(booking);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> CancelBookingAsync(Guid bookingId)
        {
            var booking = await _context.Bookings.FindAsync(bookingId);
            if (booking == null) return false;

            booking.Status = "Cancelled";
            _context.Bookings.Update(booking);
            await _context.SaveChangesAsync();
            return true;
        }
      
    }
}
