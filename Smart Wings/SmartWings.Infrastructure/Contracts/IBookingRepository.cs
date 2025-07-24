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


        Task<Booking> CreateBookingAsync(Booking booking);
        Task<Booking> GetBookingByReferenceIdAsync(string referenceId);
        Task<bool> CancelBookingAsync(string referenceId);
        Task<bool> RescheduleBookingAsync(string referenceId, DateTime newDate);

    }
}
