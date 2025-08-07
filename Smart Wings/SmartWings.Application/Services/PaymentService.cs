using System;
using System.Threading.Tasks;
using SmartWings.Application.Interfaces;
using SmartWings.Domain;
using SmartWings.Domain.Interfaces;

namespace SmartWings.Application.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepository;

        public PaymentService(IPaymentRepository paymentRepository)
        {
            _paymentRepository = paymentRepository;
        }

        public async Task<bool> ProcessPaymentAsync(Guid bookingId, Guid userId, string? upiId, string? cardNumber, string? cvv, string paymentMethod)
        {
            bool isValid = false;

            switch (paymentMethod.ToLower())
            {
                case "upi":
                    isValid = !string.IsNullOrWhiteSpace(upiId) && upiId.Contains("@");
                    break;
                case "creditcard":
                case "debitcard":
                    isValid = !string.IsNullOrWhiteSpace(cardNumber) && cardNumber.Length == 16 && !string.IsNullOrWhiteSpace(cvv) && cvv.Length == 3;
                    break;
                default:
                    return false;
            }

            if (!isValid) return false;

            var payment = new Payment
            {
                BookingId = bookingId,
                UserId = userId,
                PaymentMethod = paymentMethod,
                PaymentDate = DateTime.UtcNow,
                Status = "Completed"
            };

            await _paymentRepository.AddAsync(payment);
            return true;
        }
    }
}

