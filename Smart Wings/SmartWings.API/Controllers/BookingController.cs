using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartWings.Application.Contracts;
using SmartWings.Application.DTO;
using System;
using System.Threading.Tasks;

namespace SmartWings.API.Controllers
{
    [Authorize(Roles = "User")]
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController : ControllerBase
    {
        private readonly IBookingService _bookingService;
        private readonly INotificationService _notificationService;

        public BookingController(IBookingService bookingService, INotificationService notificationService)
        {
            _bookingService = bookingService;
            _notificationService = notificationService;
        }

        [HttpPost("book")]
        public async Task<IActionResult> BookFlight([FromBody] BookingRequestDto dto)
        {
            var result = await _bookingService.CreateBookingAsync(dto);

            if (result == null)
                return BadRequest("Invalid flight selection or booking failed.");

            await _notificationService.CreateNotificationAsync(
                dto.UserId,
                result.BookingId,
                $"Your booking for flight {result.FlightNumber} from {result.Origin} to {result.Destination} has been successfully confirmed."
            );

            return Ok(result);
        }

        [HttpGet("track/{referenceId}")]
        public async Task<IActionResult> TrackBooking(string referenceId)
        {
            var booking = await _bookingService.GetBookingDetailsAsync(referenceId);

            if (booking == null)
                return NotFound($"No booking found for reference: {referenceId}");

            return Ok(booking);
        }

        [HttpPut("cancel/{referenceId}")]
        public async Task<IActionResult> CancelBooking(string referenceId)
        {
            var booking = await _bookingService.GetBookingDetailsAsync(referenceId);

            if (booking == null)
                return NotFound("Cannot cancel this booking.");

            var success = await _bookingService.CancelBookingAsync(referenceId);

            if (success)
            {
                await _notificationService.CreateNotificationAsync(
                    booking.Userid,
                    booking.BookingId,
                    $"Your booking (Ref: {booking.BookingReference}) for flight {booking.FlightNumber} from {booking.Origin} to {booking.Destination} has been cancelled."
                );
            }

            return success ? Ok("Booking cancelled successfully.") : NotFound("Failed to cancel booking.");
        }

        [HttpPut("reschedule/{referenceId}")]
        public async Task<IActionResult> RescheduleBooking(string referenceId, [FromQuery] DateTime newDate)
        {
            var booking = await _bookingService.GetBookingDetailsAsync(referenceId);

            if (booking == null)
                return NotFound("Booking not found.");

            var success = await _bookingService.RescheduleBookingAsync(referenceId, newDate);

            if (success)
            {
                await _notificationService.CreateNotificationAsync(
                    booking.Userid,
                    booking.BookingId,
                    $"Your booking (Ref: {booking.BookingReference}) for flight {booking.FlightNumber} from {booking.Origin} to {booking.Destination} has been rescheduled to {newDate:dd MMM yyyy}."
                );
            }

            return success ? Ok("Booking rescheduled successfully.") : NotFound("Rescheduling failed.");
        }
    }
}
