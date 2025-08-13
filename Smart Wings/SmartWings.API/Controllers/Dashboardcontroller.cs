using Microsoft.AspNetCore.Mvc;
using SmartWings.Application.Contracts;
using SmartWings.Application.DTO;

namespace SmartWings.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        private readonly IAdminDashboardService _contract;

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
            return Ok(bookings ?? Enumerable.Empty<DashboardBookingDetailsDto>());
        }

        [HttpGet("upcoming-flights")]
        public async Task<ActionResult<IEnumerable<UpcomingFlightDto>>> GetUpcomingFlights([FromQuery] DateTime? fromDate)
        {
            var flights = await _contract.GetUpcomingFlightsAsync(fromDate);
            // Always return 200 OK with an array (even if empty)
            return Ok(flights ?? Enumerable.Empty<UpcomingFlightDto>());
        }
    }
}
