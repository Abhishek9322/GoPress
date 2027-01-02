using GoPress.Application.Interfaces.Services;
using Microsoft.Extensions.Configuration;
using System.Security.Cryptography;
using System.Text;

namespace GoPress.Infrastructure.Services
{
    public class OtpService : IOtpService
    {
        private readonly Byte[] _secretKey;
        public OtpService(IConfiguration configuration)
        {

            var secret = configuration["Otp:SecretKey"];

            if (string.IsNullOrWhiteSpace(secret))
            {
                throw new InvalidOperationException("OTP secret key is missing.");
            }

            try
            {
                _secretKey = Convert.FromBase64String(secret);
            }
            catch (FormatException)
            {
                throw new InvalidOperationException("OTP secret key must be valid Base64.");
            }

            if (_secretKey.Length < 32)
            {
                throw new InvalidOperationException("OTP secret key must contain at least 32 bytes.");
            }
        }
        public string GenerateOtp()
        {
           return RandomNumberGenerator.GetInt32(100000, 999999)
                                       .ToString();
        }

        public string HashOtp(string otp)
        {
            if (string.IsNullOrWhiteSpace(otp))
                throw new ArgumentException("OTP is required.");

            using var hmacalgo = new HMACSHA256(_secretKey);

            var otpBytes = Encoding.UTF8.GetBytes(otp);

            var hashBytes = hmacalgo.ComputeHash(otpBytes);

            return Convert.ToHexString(hashBytes);  //Convert.ToHexString ==>Convert in to uppercase string
        }

        public bool VerifyOtp(string otp, string hashedOtp)
        {
            if (string.IsNullOrWhiteSpace(otp) || string.IsNullOrWhiteSpace(hashedOtp))
            {
                return false;
            }

            try
            {
                var expectedHash = Convert.FromHexString(hashedOtp);

                var actualHash = Convert.FromHexString(HashOtp(otp));

                return CryptographicOperations.FixedTimeEquals(actualHash,expectedHash);
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
