using System;
using System.Threading.Tasks;
using SmartWings.Domain;

namespace SmartWings.Infrastructure.Contracts
{
    /// <summary>
    /// Contract for booking-related data operations.
    /// </summary>
    public interface IBookingRepository
    {
        /// <summary>
        /// Creates a new booking record.
        /// </summary>
        /// <param name="booking">The booking entity to be created.</param>
        /// <returns>The created booking with generated reference ID.</returns>
        Task<Booking> CreateBookingAsync(Booking booking);

        /// <summary>
        /// Retrieves a booking by its reference ID.
        /// </summary>
        /// <param name="referenceId">The unique booking reference ID.</param>
        /// <returns>The booking if found; otherwise, null.</returns>
        Task<Booking> GetBookingByReferenceIdAsync(string referenceId);

        /// <summary>
        /// Cancels a booking using the reference ID.
        /// </summary>
        /// <param name="referenceId">The booking reference ID.</param>
        /// <returns>True if cancellation is successful; otherwise, false.</returns>
        Task<bool> CancelBookingAsync(string referenceId);

        /// <summary>
        /// Reschedules a booking to a new departure date.
        /// </summary>
        /// <param name="referenceId">The booking reference ID.</param>
        /// <param name="newDate">The new departure date and time.</param>
        /// <returns>True if rescheduling is successful; otherwise, false.</returns>
        Task<bool> RescheduleBookingAsync(string referenceId, DateTime newDate);
    }
}
