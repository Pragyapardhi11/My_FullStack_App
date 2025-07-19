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
        Task<BookingDetailsDto> GetBookingDetailsAsync(string bookingReferenceId);
        Task<bool> CancelBookingAsync(string bookingReferenceId);
        Task<bool> RescheduleBookingAsync(string bookingReferenceId, DateTime newDate);
    }
}
