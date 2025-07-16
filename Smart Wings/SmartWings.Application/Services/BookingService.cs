using SmartWings.Application.Contracts;
using SmartWings.Application.DTO;
using SmartWings.Domain;
using SmartWings.Infrastructure.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartWings.Application.Services
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepository _bookingRepo;
        

        public BookingService(IBookingRepository bookingRepo)
        {
            _bookingRepo = bookingRepo;
      
        }
        public async Task<BookingDetailsDto> CreateBookingAsync(BookingRequestDto dto)
        {
            var booking = await _bookingRepo.BookFlightAsync(dto.UserId, dto.FlightId, dto.SeatNumber, dto.TravelClass);
            return booking == null ? null : ConvertToDto(booking);
        }

        public async Task<BookingDetailsDto> GetBookingByIdAsync(Guid bookingId)
        {
            var booking = await _bookingRepo.GetBookingDetailsAsync(bookingId);
            return booking == null ? null : ConvertToDto(booking);
        }

        public async Task<IEnumerable<BookingDetailsDto>> GetUserBookingsAsync(Guid userId)
        {
            var bookings = await _bookingRepo.GetUserBookingHistoryAsync(userId);
            return bookings.Select(b => ConvertToDto(b));
        }

        private BookingDetailsDto ConvertToDto(Booking booking)
        {
            return new BookingDetailsDto
            {
                BookingId = booking.BookingId,
                FlightNumber = booking.Flight?.FlightNumber,
                Origin = booking.Flight?.Origin,
                Destination = booking.Flight?.Destination,
                BookingDate = booking.BookingDate,
                SeatNumber = booking.SeatNumber,
                TravelClass = booking.Class,
                Status = booking.Status
            };
        }
    }
}
