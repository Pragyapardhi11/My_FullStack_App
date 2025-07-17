using SmartWings.Application.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartWings.Application.Contracts
{
    public interface IBookingService
    {
        Task<BookingDetailsDto> CreateBookingAsync(BookingRequestDto dto);
        Task<BookingDetailsDto> GetBookingByIdAsync(Guid bookingId);


        //Get all bookings made by a user.
        //Returns a list(IEnumerable) of booking DTOs.
        Task<IEnumerable<BookingDetailsDto>> GetUserBookingsAsync(Guid userId);
    }
}
