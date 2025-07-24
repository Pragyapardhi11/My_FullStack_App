using SmartWings.Application.Contracts;
using SmartWings.Application.DTO;
using SmartWings.Domain;
using SmartWings.Infrastructure.Contracts;
using SmartWings.Infrastructure.Repositories;

namespace SmartWings.Application.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentRepository _paymentRepository;
        private readonly IBookingRepository _bookingRepository;

        public PaymentService(IPaymentRepository paymentRepository, IBookingRepository bookingRepository)
        {
            _paymentRepository = paymentRepository;
            _bookingRepository = bookingRepository;
        }

        public async Task<PaymentResultDto> CreatePaymentAsync(PaymentRequestDto dto)
        {
            var booking = await _bookingRepository.GetBookingDetailsAsync(dto.BookingId);
            if (booking == null)
                return null;

            var payment = new Payment
            {
                PaymentId = Guid.NewGuid(),
                BookingId = dto.BookingId,
                Amount = dto.Amount,
                PaymentMethod = dto.PaymentMethod,
                PaymentDate = DateTime.UtcNow,
                Status = "Completed"
            };

            var savedPayment = await _paymentRepository.AddPaymentAsync(payment);

            return new PaymentResultDto
            {
                PaymentId = savedPayment.PaymentId,
                BookingId = savedPayment.BookingId,
                Amount = savedPayment.Amount,
                PaymentMethod = savedPayment.PaymentMethod,
                PaymentDate = savedPayment.PaymentDate,
                Status = savedPayment.Status
            };
        }

        public async Task<IEnumerable<PaymentResultDto>> GetAllPaymentsAsync()
        {
            var payments = await _paymentRepository.GetAllPaymentsAsync();
            return payments.Select(p => new PaymentResultDto
            {
                PaymentId = p.PaymentId,
                BookingId = p.BookingId,
                Amount = p.Amount,
                PaymentMethod = p.PaymentMethod,
                PaymentDate = p.PaymentDate,
                Status = p.Status
            });
        }

        public async Task<PaymentResultDto> GetPaymentByIdAsync(Guid paymentId)
        {
            var payment = await _paymentRepository.GetPaymentByIdAsync(paymentId);
            if (payment == null) return null;

            return new PaymentResultDto
            {
                PaymentId = payment.PaymentId,
                BookingId = payment.BookingId,
                Amount = payment.Amount,
                PaymentMethod = payment.PaymentMethod,
                PaymentDate = payment.PaymentDate,
                Status = payment.Status
            };
        }

        public async Task<bool> DeletePaymentAsync(Guid paymentId)
        {
            return await _paymentRepository.DeletePaymentAsync(paymentId);
        }
    }
}
