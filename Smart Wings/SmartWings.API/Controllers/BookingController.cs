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
        [HttpPost("create")]
        public async Task<IActionResult> CreateBooking([FromBody] BookingRequestDto dto)
        {
            if (dto == null) return BadRequest("Invalid booking data.");

            var result = await _bookingService.CreateBookingAsync(dto);
            if (result == null)
                return BadRequest("Booking failed. Please verify flight and seat availability.");
            return Ok(result);
        }

        // Get booking by ID
        [HttpGet("{bookingId}")]
        public async Task<IActionResult> GetBookingById(Guid bookingId)
        {
            var result = await _bookingService.GetBookingByIdAsync(bookingId);
            if (result == null)
                return NotFound($"No booking found with ID: {bookingId}");
            return Ok(result);
        }

        // Get all bookings made by a user
        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserBookings(Guid userId)
        {
            var result = await _bookingService.GetUserBookingsAsync(userId);
            if (result == null || !result.Any())
                return NotFound("No bookings found for this user.");
            return Ok(result);
        }

    }
}
