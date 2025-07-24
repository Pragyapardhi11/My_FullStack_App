using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SmartWings.Domain;
using SmartWings.Infrastructure.Contracts;
using SmartWings.Infrastructure.DataContext;

namespace SmartWings.Infrastructure.Repositories
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly FlightDbContext _context;

        public PaymentRepository(FlightDbContext context)
        {
            _context = context;
        }

        public async Task<Payment> AddPaymentAsync(Payment payment)
        {
            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();
            return payment;
        }

        public async Task<IEnumerable<Payment>> GetAllPaymentsAsync()
        {
            return await _context.Payments
                                 .Include(p => p.Booking)
                                     .ThenInclude(b => b.Flight)
                                 .Include(p => p.Booking.User)
                                 .ToListAsync();
        }

        public async Task<Payment> GetPaymentByIdAsync(Guid paymentId)
        {
            return await _context.Payments
                                 .Include(p => p.Booking)
                                     .ThenInclude(b => b.Flight)
                                 .Include(p => p.Booking.User)
                                 .FirstOrDefaultAsync(p => p.PaymentId == paymentId);
        }

        public async Task<bool> DeletePaymentAsync(Guid paymentId)
        {
            var payment = await _context.Payments.FindAsync(paymentId);
            if (payment == null)
                return false;

            _context.Payments.Remove(payment);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
