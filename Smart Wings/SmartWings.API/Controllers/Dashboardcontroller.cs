using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmartWings.Application.Contracts;
using SmartWings.Application.DTO;
using SmartWings.Application.Services;
using SmartWings.Infrastructure.Contracts;

namespace SmartWings.API.Controllers
{
    // Marks this class as an API controller and sets the route for incoming HTTP requests.
  //  [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        // Dependency injection for the admin dashboard service.
        private readonly IAdminDashboardService _contract;

        // Constructor that initializes the service contract.
        public DashboardController(IAdminDashboardService contract)
        {
            _contract = contract;
        }

        // GET: api/Dashboard/GetAllBookings
        // Retrieves all bookings from the system.
        [AllowAnonymous]
        [HttpGet("GetAllBookings")]
        public async Task<IActionResult> Get()
        {
            var bookings = await _contract.GetAllBookingsAsync();
            return Ok(bookings);

            // If needed, you can use the following for exception handling:
            // return StatusCode(StatusCodes.Status500InternalServerError, $"Internal server error: {ex.Message}");
        }

        // POST: api/Dashboard/by-dates
        // Retrieves bookings within the specified date range.
        [HttpPost("by-dates")]
        public async Task<IActionResult> GetByDateRange([FromBody] DateRangeDto dto)
        {
            var result = await _contract.GetBookingsByDateRangeAsync(dto.StartDate, dto.EndDate);
            return Ok(result);
        }

        // POST: api/Dashboard/users-by-flight
        // Retrieves a list of users/bookings based on the flight number.
        [HttpPost("users-by-flight")]
        public async Task<IActionResult> GetUsersByFlight([FromBody] FlightInputDto dto)
        {
            var result = await _contract.GetUsersByFlightAsync(dto.FlightNumber);
            return Ok(result);
        }

        // POST: api/Dashboard/revenue-by-flight
        // Retrieves total revenue generated for a specific flight.
        [HttpPost("revenue-by-flight")]
        public async Task<IActionResult> GetRevenue([FromBody] FlightInputDto dto)
        {
            var revenue = await _contract.GetRevenueByFlightAsync(dto.FlightNumber);
            return Ok(new { FlightNumber = dto.FlightNumber, Revenue = revenue });
        }

        // POST: api/Dashboard/by-route
        // Retrieves bookings based on origin and destination route.
        [HttpPost("by-route")]
        public async Task<IActionResult> GetByRoute([FromBody] RouteInputDto dto)
        {
            var result = await _contract.GetBookingsByRouteAsync(dto.Origin, dto.Destination);
            return Ok(result);
        }
    }
}
