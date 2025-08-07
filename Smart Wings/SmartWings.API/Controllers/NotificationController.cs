using Microsoft.AspNetCore.Mvc;
using SmartWings.Application.DTOs;
using SmartWings.Application.Interfaces;
using SmartWings.Domain;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SmartWings.Application.Contracts;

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

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<Notification>>> GetNotificationsByUserId(Guid userId)
        {
            var notifications = await _notificationService.GetNotificationsByUserIdAsync(userId);

            if (notifications == null)
                return NotFound($"No notifications found for user ID: {userId}");

            return Ok(notifications);
        }
    }
}
