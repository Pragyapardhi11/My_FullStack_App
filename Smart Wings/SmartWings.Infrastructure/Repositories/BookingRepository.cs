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

        public async Task<Booking> CreateBookingAsync(Booking booking)
        {
            booking.BookingReferenceId = GenerateReferenceId();
            booking.BookingDate = DateTime.UtcNow;
            booking.Status = "Confirmed";

            await _context.Bookings.AddAsync(booking);
            await _context.SaveChangesAsync();
            return booking;
        }

        public async  Task<Booking> GetBookingByReferenceIdAsync(string bookingreferenceId)
        {
            return await _context.Bookings
            .Include(b => b.Flight)
            .Include(b => b.User)
            .FirstOrDefaultAsync(b => b.BookingReferenceId == bookingreferenceId);
        }

        public async Task<bool> CancelBookingAsync(string bookingreferenceId)
        {
            var booking = await GetBookingByReferenceIdAsync(bookingreferenceId);
            if (booking == null || booking.Status == "Cancelled") return false;

            booking.Status = "Cancelled";
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RescheduleBookingAsync(string bookingreferenceId, DateTime newDate)
        {
            var booking = await GetBookingByReferenceIdAsync(bookingreferenceId);
            if (booking == null || booking.Status == "Cancelled") return false;

            booking.Flight.DepartureTime = newDate;
            booking.Status = "Rescheduled";
            await _context.SaveChangesAsync();
            return true;
        }

        private string GenerateReferenceId()
        {
            var suffix = new Random().Next(100, 999);
            return $"BK-{DateTime.UtcNow:yyMMddHHmmss}-{suffix}";
        }
    }
}
