using GoPress.Application.Features.Orders.Responses;
using GoPress.Domain.Enums;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoPress.Application.Features.Support.CreateSupportTicket.Command
{
    public class UpdateSupportTicketStatusCommand:IRequest<Response<bool>>
    {
        public int TicketId { get; set; }
        public SupportTicketStatusEnum status { get; set; }
    }
}
