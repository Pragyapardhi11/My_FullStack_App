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
        [HttpGet("revenue/{aircraftModel}")]
        public IActionResult GetRevenueByAircraftModel(string aircraftModel)
        {
            var revenue = _contract.GetTotalRevenueByAircraftModel(aircraftModel);
            return Ok(revenue);
        }
        
        [HttpGet("bookings")]
        public async Task<ActionResult<IEnumerable<DashboardBookingDetailsDto>>> GetBookingsByFlight(
           [FromQuery] string flightNumber,
           [FromQuery] DateTime? departureDate)
        {
            if (string.IsNullOrEmpty(flightNumber))
            {
                return BadRequest("Flight number is required.");
            }

            var bookings = await _contract.GetBookingsByFlightNumberAndDepartureDateAsync(flightNumber, departureDate);

            if (bookings == null)
            {
                return NotFound();
            }

            return Ok(bookings);
        }
        [HttpGet("upcoming-flights")]
        public async Task<ActionResult<IEnumerable<UpcomingFlightDto>>> GetUpcomingFlights([FromQuery] DateTime? fromDate)
        {
            var flights = await _contract.GetUpcomingFlightsAsync(fromDate);

            if (flights == null || !flights.Any())
            {
                return NotFound("No upcoming flights found.");
            }

            return Ok(flights);
        }


    }
}
