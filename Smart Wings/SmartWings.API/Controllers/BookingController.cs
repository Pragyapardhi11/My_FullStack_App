using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartWings.Application.Contracts;
using SmartWings.Application.DTO;

namespace SmartWings.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingController : ControllerBase
    {
        private readonly IBookingService _bookingService;

        public BookingController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }

        //create a booking
        [HttpPost("book")]
        public async Task<IActionResult> BookFlight([FromBody] BookingRequestDto dto)
        {
            var result = await _bookingService.CreateBookingAsync(dto);
            if (result == null)
                return BadRequest("Invalid flight selection or booking failed.");

            return Ok(result);
        }


        // Get booking details by referenceId
        [HttpGet("track/{reference}")]
        public async Task<IActionResult> TrackBooking(string referenceId)
        {
            var booking = await _bookingService.GetBookingDetailsAsync(referenceId);
            if (booking == null)
                return NotFound($"No booking found for reference: {referenceId}");

            return Ok(booking);
        }

        // cancel the booking
        [HttpPut("cancel/{reference}")]
        public async Task<IActionResult> CancelBooking(string referenceId)
        {
            var success = await _bookingService.CancelBookingAsync(referenceId);
            return success ? Ok("Booking cancelled successfully.") : NotFound("Cannot cancel this booking.");
        }

        // Reschedule the booking 
        [HttpPut("reschedule/{reference}")]
        public async Task<IActionResult> RescheduleBooking(string referenceId, [FromQuery] DateTime newDate)
        {
            var success = await _bookingService.RescheduleBookingAsync(referenceId, newDate);
            return success ? Ok("Booking rescheduled successfully.") : NotFound("Cannot reschedule this booking.");
        }

    }
}
