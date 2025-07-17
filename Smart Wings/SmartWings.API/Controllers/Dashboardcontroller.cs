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
        public readonly AdminDashboardInterface _contract;
        public DashboardController(AdminDashboardInterface contract)
        {
            _contract = contract;
        }
        [HttpGet("GetAllBookings")]
        public IActionResult Get()
        {
           
            try
            {
                var bookings = _contract.GetAllBookingsAsync().Result;
                return Ok(bookings);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError, $"Internal server error: {ex.Message}");
            }
        }
       
        [HttpGet("UserCountRevenueByAircraft")]
        public async Task<ActionResult<IEnumerable<RevenueByFlightDto>>> GetUserCountRevenueByAircraft()
        {
            var result = await _contract.GetUserCountAndRevenueByAircraftModelAsync();
            return Ok(result);
        }


        [HttpGet("UserCountByRoute")]
        public async Task<ActionResult<IEnumerable<UserCountByRouteDto>>> GetUserCountByRoute()
        {
            var result = await _contract.GetUserCountByRouteAsync();
            return Ok(result);
        }
        [HttpGet("UserCountByFlight")]
        public async Task<ActionResult<IEnumerable<UserCountByFlightDto>>> GetUserCountByFlight()
        {
            var result = await _contract.GetUserCountByFlightNumberAndModelAsync();
            return Ok(result);
        }
    }
}
