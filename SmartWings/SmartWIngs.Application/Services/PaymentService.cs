using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SmartWings.Application.DTOs;
using SmartWings.Application.Interfaces;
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

        public async Task<PaymentResultDto> MakePaymentAsync(PaymentRequestDto request)
        {
            var payment = new Payment
            {
                BookingId = request.BookingId
            };

            var result = await _paymentRepo.SavePaymentAsync(payment);

            return new PaymentResultDto
            {
                Success = true,
                Message = "Payment successful",
                PaymentId = result.PaymentId
            };
        }
    }
}
