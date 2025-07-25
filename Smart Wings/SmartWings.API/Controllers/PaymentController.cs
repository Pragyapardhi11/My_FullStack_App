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

        [HttpPost("upi")]
        public async Task<IActionResult> ProcessUpiPayment([FromBody] PaymentRequestDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // Updated to use the correct method from IPaymentService
            var isSuccess = await _paymentService.ProcessPaymentAsync(dto.BookingId, dto.UpiId);

            if (!isSuccess)
                return BadRequest(new { message = "UPI Payment Failed. Invalid UPI ID." });

            return Ok(new
            {
                message = "Payment completed and saved!",
                data = dto
            });
        }
    }
}
