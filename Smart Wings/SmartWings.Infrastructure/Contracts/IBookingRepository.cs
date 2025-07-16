using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SmartWings.Domain;


namespace SmartWings.Infrastructure.Contracts
{
    public interface IBookingRepository
    {
        Task<IEnumerable<Flight>> SearchFlightsAsync(string origin, string destination, DateTime date);
        Task<Flight> GetFlightDetailsAsync(Guid flightId);
        Task<Booking> BookFlightAsync(Guid userId, Guid flightId, string seatNumber, string travelClass);
        Task<Booking> GetBookingDetailsAsync(Guid bookingId);
        Task<IEnumerable<Booking>> GetUserBookingHistoryAsync(Guid userId);
        Task<string> GenerateReferenceAsync(Guid bookingId);
        Task<bool> RescheduleBookingAsync(Guid bookingId, Guid newFlightId, string newSeatNumber, string newClass);
        Task<bool> CancelBookingAsync(Guid bookingId);
    }
}
