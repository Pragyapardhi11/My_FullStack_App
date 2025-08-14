using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using SmartWings.Application.Contracts;
using SmartWings.Application.DTO;
using SmartWings.Application.DTOs;
using SmartWings.Application.Interfaces;

namespace SmartWings.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _paymentService;
        private readonly INotificationService _notificationService;
        private readonly IBookingService _bookingService;
        private readonly IUserService _userService;

        public PaymentController(
            IPaymentService paymentService,
            INotificationService notificationService,
            IBookingService bookingService,
            IUserService userService)
        {
            _paymentService = paymentService;
            _notificationService = notificationService;
            _bookingService = bookingService;
            _userService = userService;
        }

        [HttpPost("process")]
        public async Task<IActionResult> ProcessPayment([FromBody] PaymentRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var isSuccess = await _paymentService.ProcessPaymentAsync(
                dto.BookingId, dto.UserId, dto.UpiId, dto.CardNumber, dto.CVV, dto.PaymentMethod, dto.Amount);

            if (!isSuccess)
                return BadRequest(new { message = $"{dto.PaymentMethod} Payment Failed. Invalid credentials." });

            var booking = await _bookingService.GetBookingByIdAsync(dto.BookingId);
            var user = await _userService.GetUserByIdAsync(dto.UserId);

            if (booking == null || user == null)
                return NotFound("Booking or user details not found.");

            await _notificationService.CreateNotificationAsync(
                dto.UserId,
                dto.BookingId,
                $"Your booking for flight {booking.FlightNumber} from {booking.Origin} to {booking.Destination} has been successfully confirmed."
            );

            await _notificationService.SendEmailAsync(
                user.Email,
                "Booking confirmed ??",
                $"Dear {user.UserName},\n\nYour booking for flight {booking.FlightNumber} from {booking.Origin} to {booking.Destination} has been successfully confirmed.Your booking reference number is {booking.BookingReference}\n\nThank you for choosing SmartWings!"
            );

            return Ok(new
            {
                message = "Payment completed and confirmation sent!",
                bookingId = booking.BookingId
            });
        }


    }
}
