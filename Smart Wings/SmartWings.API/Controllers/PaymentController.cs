using Microsoft.AspNetCore.Mvc;
using SmartWings.Application.Contracts;
using SmartWings.Application.DTO;

namespace SmartWings.API.Controllers
{
    [ApiController]
    [Route("api/payments")]
    public class PaymentController : ControllerBase
    {
        private readonly IPaymentService _paymentService;

        public PaymentController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [HttpPost]
        public async Task<ActionResult<PaymentResultDto>> CreatePayment([FromBody] PaymentRequestDto dto)
        {
            var result = await _paymentService.CreatePaymentAsync(dto);
            if (result == null) return NotFound("Booking not found for the provided BookingId.");
            return CreatedAtAction(nameof(GetPaymentById), new { paymentId = result.PaymentId }, result);
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PaymentResultDto>>> GetAllPayments()
        {
            var payments = await _paymentService.GetAllPaymentsAsync();
            return Ok(payments);
        }

        [HttpGet("{paymentId}")]
        public async Task<ActionResult<PaymentResultDto>> GetPaymentById(Guid paymentId)
        {
            var result = await _paymentService.GetPaymentByIdAsync(paymentId);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpDelete("{paymentId}")]
        public async Task<IActionResult> DeletePayment(Guid paymentId)
        {
            var deleted = await _paymentService.DeletePaymentAsync(paymentId);
            if (!deleted) return NotFound();
            return NoContent();
        }
    }
}
