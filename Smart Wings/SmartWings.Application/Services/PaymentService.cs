using System;
using System.Threading.Tasks;
using SmartWings.Application.Interfaces;

namespace SmartWings.Application.Services
{
    public class PaymentService : IPaymentService
    {
        public async Task<bool> ProcessPaymentAsync(Guid bookingId, string upiId)
        {
            // Basic UPI format validation
            if (string.IsNullOrWhiteSpace(upiId) || !upiId.Contains("@"))
                return false;

            // Simulate success - in real life, connect to a payment gateway
            Console.WriteLine($"[PaymentService] UPI Payment successful for Booking ID: {bookingId} via UPI: {upiId}");

            // Simulated delay (e.g., external service call)
            await Task.Delay(500);

            return true;
        }
    }
}
