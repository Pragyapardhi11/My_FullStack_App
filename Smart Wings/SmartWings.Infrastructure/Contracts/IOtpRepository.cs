using SmartWings.Domain;

namespace SmartWings.Infrastructure.Contracts;

public interface IOtpRepository // This interface defines the contract for OTP repository operations (For Password Reset)
{
    Task AddAsync(OtpRecord otpRecord);
    Task<OtpRecord> GetValidOtpAsync(string email, string otp);
    Task UpdateAsync(OtpRecord otpRecord);
}