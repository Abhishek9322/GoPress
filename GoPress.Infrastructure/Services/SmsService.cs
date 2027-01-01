using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GoPress.Application.Interfaces.Services;

namespace GoPress.Infrastructure.Services
{
    public class SmsService : ISmsService
    {
        public SmsService()
        {
            
        }
        public Task SendSmsAsync(string phoneNumber, string message)
        {
            throw new NotImplementedException();
        }
    }
}
