using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SmartWings.Application.DTOs;

namespace SmartWings.Application.Interfaces
{
    public interface IPaymentService
    {
        Task<PaymentResultDto> MakePaymentAsync(PaymentRequestDto request);
    }
}
