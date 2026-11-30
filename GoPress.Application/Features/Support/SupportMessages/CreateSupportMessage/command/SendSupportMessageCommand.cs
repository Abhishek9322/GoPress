using GoPress.Application.Features.Orders.Responses;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoPress.Application.Features.Support.SupportMessages.CreateSupportMessage.command
{
    public class SendSupportMessageCommand:IRequest<Response<int>>
    {
        public int SupportTicketId { get; set; }

        public int SenderId { get; set; }

        public string Message { get; set; }

        public bool IsAdmin { get; set; }
    }
}
