using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SmartWings.Application.DTO;

namespace SmartWings.Application.Contracts
{
    public interface IPaymentService
    {
        Task<PaymentResultDto> CreatePaymentAsync(PaymentRequestDto request);
        Task<IEnumerable<PaymentResultDto>> GetAllPaymentsAsync();
        Task<PaymentResultDto> GetPaymentByIdAsync(Guid id);
        Task<bool> DeletePaymentAsync(Guid id);
    }
}
