using System;

namespace SmartWings.Application.DTOs
{
    public class PaymentRequestDto
    {
        public Guid BookingId { get; set; }
        public Guid UserId { get; set; }
        public string? UpiId { get; set; }
        public decimal Amount { get; set; }
    }

    public class PaymentResponseDto
    {
        public Guid PaymentId { get; set; }
        public Guid BookingId { get; set; }
        public string? UpiId { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; } = "Pending";
        public DateTime PaidAt { get; set; }
    }
}