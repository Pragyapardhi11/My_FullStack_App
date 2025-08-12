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

        public async Task<bool> ProcessPaymentAsync(Guid bookingId, Guid userId, string? upiId, string? cardNumber, string? cvv, string paymentMethod, decimal amount)

        {
            bool isValid = false;
            var method = paymentMethod.ToLower();

            switch (method)
            {
                case "upi":
                    isValid = !string.IsNullOrWhiteSpace(upiId) && upiId.Contains("@");
                    break;

                case "card":
                    isValid =
                        !string.IsNullOrWhiteSpace(cardNumber) &&
                        cardNumber.Length == 16 &&
                        !string.IsNullOrWhiteSpace(cvv) &&
                        cvv.Length == 3;
                    break;

                default:
                    return false; // Unsupported method
            }

            if (!isValid) return false;

            var payment = new Payment
            {
                BookingId = bookingId,
                UserId = userId,
                PaymentMethod = method,
                PaymentDate = DateTime.UtcNow,
                Status = "Completed",
                Amount = amount // ✅ Add this
            };

            await _paymentRepository.AddAsync(payment);
            return true;
        }

    }
}

