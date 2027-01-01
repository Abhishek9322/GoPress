using GoPress.Application.Interfaces.Services;

namespace GoPress.Infrastructure.Services
{
    public class OtpService : IOtpService
    {
        public OtpService()
        {
            
        }
        public string GenerateOtp()
        {
            throw new NotImplementedException();
        }

        public string HashOtp(string otp)
        {
            throw new NotImplementedException();
        }

        public bool VerifyOtp(string otp, string hashedOtp)
        {
            throw new NotImplementedException();
        }
    }
}
