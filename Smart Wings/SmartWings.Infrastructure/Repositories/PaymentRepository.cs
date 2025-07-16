using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SmartWings.Domain;
using SmartWings.Infrastructure.Contracts;
using SmartWings.Infrastructure.DataContext; // Add this line if SmartWingsDbContext is in this namespace

namespace SmartWings.Infrastructure.Repositories
{
    public class PaymentRepository : IPaymentContract
    {
        private readonly FlightDbContext _context;

        public PaymentRepository(FlightDbContext context)
        {
            _context = context;
        }

        public async Task<Payment> ProcessPaymentAsync(Payment payment)
        {
            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();
            return payment;
        }
    }
}