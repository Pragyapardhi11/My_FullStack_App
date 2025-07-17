using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SmartWings.Domain;

namespace SmartWings.Infrastructure.Contracts
{
    public interface IPaymentContract
    {
        Task<Payment> CreatePaymentAsync(Payment payment);
        Task<IEnumerable<Payment>> GetAllPaymentsAsync();
        Task<Payment> GetPaymentByIdAsync(Guid id);
        Task<bool> DeletePaymentAsync(Guid id);
    }
}
