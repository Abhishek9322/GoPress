using GoPress.Application.DTOs.Support;
using GoPress.Application.Features.Orders.Responses;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoPress.Application.Features.Support.SupportMessages.GetSupportMessage.Queries
{
    public class GetSupportMessagesQuery:IRequest<Response<List<SendSupportMessageDto>>>
    {
        public int TicketId { get; set; }

        public int SenderId { get; set; }

        public bool IsAdmin { get; set; }

    }
}
