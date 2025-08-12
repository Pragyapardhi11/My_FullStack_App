
using System;
using System.Threading.Tasks;

namespace SmartWings.Application.Interfaces
{
    public interface IPaymentService
    {
        Task<bool> ProcessPaymentAsync(Guid bookingId, Guid userId, string? upiId, string? cardNumber, string? cvv, string paymentMethod, decimal amount);
    }
}