using SmartWings.Domain;
using SmartWings.Infrastructure.DataContext;
using Microsoft.EntityFrameworkCore;
using SmartWings.Infrastructure.Contracts;

namespace SmartWings.Infrastructure.Repositories
{
    public class OtpRepository : IOtpRepository // Interface for OtpRepository (For Password Reset)
    {
        private readonly FlightDbContext _context;

        public OtpRepository(FlightDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(OtpRecord otpRecord)
        {
            await _context.OtpRecords.AddAsync(otpRecord);
            await _context.SaveChangesAsync();
        }

        public async Task<OtpRecord> GetValidOtpAsync(string email, string otp)
        {
            return await _context.OtpRecords
                .FirstOrDefaultAsync(x => x.Email == email && x.Otp == otp && !x.IsUsed);
        }

        public async Task UpdateAsync(OtpRecord otpRecord)
        {
            _context.OtpRecords.Update(otpRecord);
            await _context.SaveChangesAsync();
        }
    }
}