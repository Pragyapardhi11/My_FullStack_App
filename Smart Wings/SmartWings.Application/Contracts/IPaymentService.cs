using SmartWings.Application.DTO;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SmartWings.Application.Contracts
{
    public interface IPaymentService
    {
        Task<PaymentResultDto> CreatePaymentAsync(PaymentRequestDto dto);
        Task<IEnumerable<PaymentResultDto>> GetAllPaymentsAsync();
        Task<PaymentResultDto> GetPaymentByIdAsync(Guid paymentId);
        Task<bool> DeletePaymentAsync(Guid paymentId);
    }
}
