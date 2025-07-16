using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SmartWings.Application.Contracts;
using SmartWings.Application.DTO;
using SmartWings.Domain;
using SmartWings.Infrastructure.Contracts;

namespace SmartWings.Application.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentContract _paymentRepo;

        public PaymentService(IPaymentContract paymentRepo)
        {
            _paymentRepo = paymentRepo;
        }

        public async Task<PaymentResultDto> ProcessPaymentAsync(PaymentRequestDto dto)
        {
            var payment = new Payment
            {
                BookingId = dto.BookingId,
                Amount = dto.Amount,
                PaymentMethod = dto.PaymentMethod,
                PaymentStatus = "Success",
                PaymentDate = DateTime.UtcNow,
                
            };

            var saved = await _paymentRepo.ProcessPaymentAsync(payment);

            return new PaymentResultDto
            {
                PaymentId = saved.PaymentId,
                PaymentStatus = saved.PaymentStatus,
                PaymentDate = saved.PaymentDate
            };
        }
    }
}
