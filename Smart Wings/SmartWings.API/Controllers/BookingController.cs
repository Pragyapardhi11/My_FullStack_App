using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartWings.Application.Contracts;
using SmartWings.Application.DTO;

namespace SmartWings.API.Controllers
{
    /// <summary>
    /// Handles booking-related HTTP requests.
    /// </summary>
    [Authorize(Roles = "User")]
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController : ControllerBase
    {
        private readonly IBookingService _bookingService;

        /// <summary>
        /// Injects the booking service.
        /// </summary>
        public BookingController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        /// <summary>
        /// Creates a new flight booking.
        /// </summary>
        /// <param name="dto">Booking input details.</param>
        /// <returns>Booking confirmation or error.</returns>
        //[Authorize(Roles = "User")]
        [HttpPost("book")]
        public async Task<IActionResult> BookFlight([FromBody] BookingRequestDto dto)
        {
            var result = await _bookingService.CreateBookingAsync(dto);

            if (result == null)
                return BadRequest("Invalid flight selection or booking failed."); // Return error if booking fails

            return Ok(result); // Return booking confirmation
        }

        /// <summary>
        /// Gets booking info by reference ID.
        /// </summary>
        /// <param name="referenceId">Booking reference ID.</param>
        /// <returns>Booking details or 404.</returns>
        [HttpGet("track/{referenceId}")]
        public async Task<IActionResult> TrackBooking(string referenceId)
        {
            var booking = await _bookingService.GetBookingDetailsAsync(referenceId);

            if (booking == null)
                return NotFound($"No booking found for reference: {referenceId}"); // Not found

            return Ok(booking); // Return booking details
        }

        /// <summary>
        /// Cancels an existing booking.
        /// </summary>
        /// <param name="referenceId">Booking reference ID.</param>
        /// <returns>Success or failure message.</returns>
        [HttpPut("cancel/{referenceId}")]
        public async Task<IActionResult> CancelBooking(string referenceId)
        {
            var success = await _bookingService.CancelBookingAsync(referenceId);

            return success
                ? Ok("Booking cancelled successfully.")
                : NotFound("Cannot cancel this booking."); // Failed to cancel
        }

        /// <summary>
        /// Reschedules an existing booking to a new date.
        /// </summary>
        /// <param name="referenceId">Booking reference ID.</param>
        /// <param name="newDate">New date for the booking.</param>
        /// <returns>Success or failure message.</returns>
        [HttpPut("reschedule/{referenceId}")]
        public async Task<IActionResult> RescheduleBooking(string referenceId, [FromQuery] DateTime newDate)
        {
            var success = await _bookingService.RescheduleBookingAsync(referenceId, newDate);

            return success
                ? Ok("Booking rescheduled successfully.")
                : NotFound("Cannot reschedule this booking."); // Reschedule failed
        }
    }
}
