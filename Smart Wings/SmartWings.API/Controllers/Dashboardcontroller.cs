using SmartWings.Application.DTO;
using SmartWings.Application.Contracts;
using SmartWings.Application.Services;
using SmartWings.Infrastructure.Contracts;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace SmartWings.API.Controllers
{
    
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        public readonly IAdminDashboardService _contract;
        public DashboardController(IAdminDashboardService contract)
        {
            _contract = contract;
        }
        [HttpGet("GetAllBookings")]
        public async Task<IActionResult> Get()
        {



            var bookings = await _contract.GetAllBookingsAsync();
            return Ok(bookings);


            //return StatusCode(StatusCodes.Status500InternalServerError, $"Internal server error: {ex.Message}");

        }
        [HttpPost("by-dates")]
        public async Task<IActionResult> GetByDateRange([FromBody] DateRangeDto dto)
        {
            var result = await _contract.GetBookingsByDateRangeAsync(dto.StartDate, dto.EndDate);
            return Ok(result);
        }
        [HttpPost("users-by-flight")]
        public async Task<IActionResult> GetUsersByFlight([FromBody] FlightInputDto dto)
        {
            var result = await _contract.GetUsersByFlightAsync(dto.FlightNumber);
            return Ok(result);
        }
        [HttpPost("revenue-by-flight")]
        public async Task<IActionResult> GetRevenue([FromBody] FlightInputDto dto)
        {
            var revenue = await _contract.GetRevenueByFlightAsync(dto.FlightNumber);
            return Ok(new { FlightNumber = dto.FlightNumber, Revenue = revenue });
        }

        [HttpPost("by-route")]
        public async Task<IActionResult> GetByRoute([FromBody] RouteInputDto dto)
        {
            var result = await _contract.GetBookingsByRouteAsync(dto.Origin, dto.Destination);
            return Ok(result);
        }


    }
}
