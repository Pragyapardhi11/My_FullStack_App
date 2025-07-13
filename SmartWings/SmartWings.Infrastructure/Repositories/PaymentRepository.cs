using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using SmartWings.Domain;
using SmartWings.Infrastructure.Contracts;
using SmartWings.Infrastructure.DBContext;

namespace SmartWings.Infrastructure.Repositories
{
    public class PaymentRepository : IPaymentContract
    {
        private readonly SmartWingsDbContext _context;

        public PaymentRepository(SmartWingsDbContext context)
        {
            _context = context;
        }

        public async Task<Payment> SavePaymentAsync(Payment payment)
        {
            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();
            return payment;
        }

        public async Task<Payment?> GetByBookingIdAsync(int bookingId)
        {
            return await _context.Payments.FirstOrDefaultAsync(p => p.BookingId == bookingId);
        }
    }
}
