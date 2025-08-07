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

        public PaymentController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpPost("process")]
        public async Task<IActionResult> ProcessPayment([FromBody] PaymentRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var isSuccess = await _paymentService.ProcessPaymentAsync(dto.BookingId, dto.UserId, dto.UpiId, dto.CardNumber, dto.CVV, dto.PaymentMethod);

            if (!isSuccess)
                return BadRequest(new { message = $"{dto.PaymentMethod} Payment Failed. Invalid credentials." });

            return Ok(new
            {
                message = "Payment completed and saved!",
                data = dto
            });
        }
    }
}
