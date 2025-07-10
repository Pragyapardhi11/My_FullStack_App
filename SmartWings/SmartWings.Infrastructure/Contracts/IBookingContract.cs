using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SmartWings.Domain;

namespace SmartWings.Infrastructure.Contracts
{
    internal interface IBookingContract
    {

        // Book a flight with seat and class selection
        Task<Booking> BookFlightAsync(int userId, int flightId, string seatNumber, string travelClass);

        // Retrieve confirmed booking details
        Task<Booking> GetBookingDetailsAsync(int bookingId);

        // Generate booking reference number
        Task<string> GenerateReferenceAsync(int bookingId);

        // Reschedule to a different flight, seat or class
        Task<bool> RescheduleBookingAsync(int bookingId, int newFlightId, string newSeatNumber, string newTravelClass);

        // Cancel an active booking
        Task<bool> CancelBookingAsync(int bookingId);
    }
}
