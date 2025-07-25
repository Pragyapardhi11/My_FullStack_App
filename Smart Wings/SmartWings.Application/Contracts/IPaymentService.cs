using System;
using System.Threading.Tasks;

namespace SmartWings.Application.Interfaces
{
    public interface IPaymentService
    {
        Task<bool> ProcessPaymentAsync(Guid bookingId, string upiId);
    }
}
