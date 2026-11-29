using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoPress.Application.DTOs.Support
{
    public class SendSupportMessageDto
    {
        public int SupportTicketId { get; set; }

        public string Message { get; set; }
    }
}
