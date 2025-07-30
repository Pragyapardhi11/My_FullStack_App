// Required namespaces for controller, DTOs, interfaces, domain models, and async programming
using Microsoft.AspNetCore.Mvc;
using SmartWings.Application.DTOs;
using SmartWings.Application.Interfaces;
using SmartWings.Domain;
using System;
using System.Threading.Tasks;
using SmartWings.Application.Contracts;

namespace SmartWings.API.Controllers
{
    // Marks this class as an API controller so ASP.NET Core can automatically handle things like model validation and routing
    [ApiController]

    // Defines the route pattern for this controller, e.g., api/notification
    [Route("api/[controller]")]
    public class NotificationController : ControllerBase
    {
        // Dependency on the notification service interface
        private readonly INotificationService _notificationService;

        // Constructor injection of the notification service
        public NotificationController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        // GET endpoint to retrieve notifications for a specific user by userId
        // Route: api/notification/user/{userId}
        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<Notification>>> GetNotificationsByUserId(Guid userId)
        {
            // Calls the service to get notifications for the provided userId
            var notifications = await _notificationService.GetNotificationsByUserIdAsync(userId);

            // If no notifications found, return 404 Not Found
            if (notifications == null)
                return NotFound($"No notifications found for user ID: {userId}");

            // If found, return 200 OK with the notifications
            return Ok(notifications);
        }
    }
}
