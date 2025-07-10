using Microsoft.EntityFrameworkCore;
using Microsoft.SqlServer.Server;
using SmartWings.Domain;
using SmartWings.Infrastructure.Contracts;
using SmartWings.Infrastructure.DBContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartWings.Infrastructure.Repositories
{
    internal class BookingRepository : IBookingContract
    {
        private readonly SmartWingsDbContext _context;

        //Constructor injection: passes the DbContext into the repository so you can access DB tables.
        public BookingRepository(SmartWingsDbContext context)
        {
            _context = context;
        }



        public async Task<Booking> BookFlightAsync(int userId, int flightId, string seatNumber, string travelClass)
        {
            var booking = new Booking
            {
                UserId = userId,
                FlightId = flightId,
                SeatNumber = seatNumber,
                TravelClass = travelClass
            };

            _context.Bookings.Add(booking);
            await _context.SaveChangesAsync();

            return booking;
        }

        public async Task<Booking> GetBookingDetailsAsync(int bookingId)
        {
            var booking = await _context.Bookings
           .Include(b => b.Flight)
           .Include(b => b.User)
           .FirstOrDefaultAsync(b => b.BookingId == bookingId);

            if (booking == null)
            {
                throw new Exception("Booking not found.");
            }

            return booking;

        }

       

        public async Task<string> GenerateReferenceAsync(int bookingId)
        {
            //Formats a booking reference string using the booking ID and current UTC timestamp.
            return await Task.FromResult($"BK-{bookingId}-{DateTime.UtcNow:yyyyMMddHHmmss}");
        }

        

        public async Task<bool> RescheduleBookingAsync(int bookingId, int newFlightId, string newSeatNumber, string newTravelClass)
        {
            var booking = await _context.Bookings.FindAsync(bookingId);
            if (booking == null) return false;

            booking.FlightId = newFlightId;
            booking.SeatNumber = newSeatNumber;
            booking.TravelClass = newTravelClass;

            _context.Bookings.Update(booking);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> CancelBookingAsync(int bookingId)
        {
            var booking = await _context.Bookings.FindAsync(bookingId);
            if (booking == null) return false;

            _context.Bookings.Remove(booking);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
