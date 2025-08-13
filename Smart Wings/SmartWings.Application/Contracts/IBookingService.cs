using SmartWings.Application.DTO;
using System;
using System.Threading.Tasks;

namespace SmartWings.Application.Contracts
{
    /// <summary>
    /// Defines service-level operations related to bookings.
    /// </summary>
    public interface IBookingService
    {
        /// <summary>
        /// Creates a new booking based on the provided booking request.
        /// </summary>
        /// <param name="dto">The booking request data transfer object.</param>
        /// <returns>The details of the created booking.</returns>
        Task<BookingDetailsDto> CreateBookingAsync(BookingRequestDto dto);

        /// <summary>
        /// Retrieves full booking details by booking reference ID.
        /// </summary>
        /// <param name="bookingReferenceId">The unique booking reference ID.</param>
        /// <returns>The full booking details if found.</returns>
        Task<BookingDetailsDto> GetBookingDetailsAsync(string bookingReferenceId);

        /// <summary>
        /// Cancels an existing booking using the booking reference ID.
        /// </summary>
        /// <param name="bookingReferenceId">The unique booking reference ID.</param>
        /// <returns>True if the booking was successfully cancelled; otherwise, false.</returns>
        Task<bool> CancelBookingAsync(string bookingReferenceId);

        /// <summary>
        /// Reschedules an existing booking by setting a new flight date.
        /// </summary>
        /// <param name="bookingReferenceId">The unique booking reference ID.</param>
        /// <param name="newDate">The new departure date and time.</param>
        /// <returns>True if the booking was successfully rescheduled; otherwise, false.</returns>
        Task<bool> RescheduleBookingAsync(string bookingReferenceId, DateTime newDate);

        /// <summary>
        /// Retrieves booking details using the internal booking ID.
        /// </summary>
        /// <param name="bookingId">The unique booking ID (GUID).</param>
        /// <returns>The booking details if found.</returns>
        Task<BookingDetailsDto> GetBookingByIdAsync(Guid bookingId);

        Task<List<BookingDetailsDto>> GetAllBookingsByUserIdAsync(Guid userId);

    }
}
