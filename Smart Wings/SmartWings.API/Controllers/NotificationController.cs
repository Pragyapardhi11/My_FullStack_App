using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SmartWings.Application.DTOs;
using SmartWings.Application.Interfaces;

namespace SmartWings.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationService _notificationService;

        public NotificationController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        [HttpPost("send")]
        public async Task<IActionResult> Send([FromBody] NotificationDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _notificationService.SendNotificationAsync(dto);

            return Ok(new { message = "Notification sent successfully." });
        }
    }
}
