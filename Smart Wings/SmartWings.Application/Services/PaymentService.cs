using System;
using System.Collections.Generic;
using System.Linq;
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

        public async Task<PaymentResultDto> CreatePaymentAsync(PaymentRequestDto requestDto)
        {
            var payment = new Payment
            {
                BookingId = requestDto.BookingId,
                Amount = requestDto.Amount,
                PaymentMethod = requestDto.PaymentMethod,
                PaymentStatus = "Success", // Default value
                PaymentDate = DateTime.UtcNow
            };

            var created = await _paymentRepo.CreatePaymentAsync(payment);

            return new PaymentResultDto
            {
                PaymentId = created.PaymentId,
                PaymentStatus = created.PaymentStatus,
                PaymentDate = created.PaymentDate
            };
        }

        public async Task<IEnumerable<PaymentResultDto>> GetAllPaymentsAsync()
        {
            var payments = await _paymentRepo.GetAllPaymentsAsync();
            return payments.Select(p => new PaymentResultDto
            {
                PaymentId = p.PaymentId,
                PaymentStatus = p.PaymentStatus,
                PaymentDate = p.PaymentDate
            });
        }

        public async Task<PaymentResultDto> GetPaymentByIdAsync(Guid id)
        {
            var payment = await _paymentRepo.GetPaymentByIdAsync(id);
            if (payment == null) return null;

            return new PaymentResultDto
            {
                PaymentId = payment.PaymentId,
                PaymentStatus = payment.PaymentStatus,
                PaymentDate = payment.PaymentDate
            };
        }

        public async Task<bool> DeletePaymentAsync(Guid id)
        {
            return await _paymentRepo.DeletePaymentAsync(id);
        }
    }
}
