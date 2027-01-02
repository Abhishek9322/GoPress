using GoPress.Application.Interfaces.Services;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace GoPress.Infrastructure.Services
{
    public class SmsService : ISmsService
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;
        public SmsService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }
        public async Task SendSmsAsync(string phoneNumber, string message)
        {
            var authKey = _configuration["MSG91:AuthKey"];
            var templateId = _configuration["MSG91:TemplateId"];


            if (string.IsNullOrWhiteSpace(authKey) ||string.IsNullOrWhiteSpace(templateId))
            {
                throw new InvalidOperationException("MSG91 configuration is missing.");
            }

            var payload = new
            {
                template_id = templateId,
                recipients = new[]
              {
                    new
                    {
                        mobiles = NormalizeIndianNumber(phoneNumber),
                        VAR1 = message
                    }
                }
            };

            using var request = new HttpRequestMessage( HttpMethod.Post,"https://control.msg91.com/api/v5/flow");

            request.Headers.Add("authkey", authKey);
            request.Headers.Add("accept", "application/json");

            request.Content=JsonContent.Create(payload);
            using var response = await _httpClient.SendAsync(request);

            var responseContent =await response.Content.ReadAsStringAsync();

            response.EnsureSuccessStatusCode();

            using var json = JsonDocument.Parse(responseContent);

            var root = json.RootElement;

            if (!root.TryGetProperty("type", out var type) ||!string.Equals(type.GetString(),"success",StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("MSG91 failed to accept the SMS request.");
            }
        
        }

        private static string NormalizeIndianNumber(string number)
        {
            var digits = new string(number.Where(char.IsDigit).ToArray());

            if (digits.Length == 10) return "91" + digits;

            if (digits.Length == 12 && digits.StartsWith("91"))return digits;

            throw new ArgumentException("Invalid Indian mobile number.");
        }
    }
}
