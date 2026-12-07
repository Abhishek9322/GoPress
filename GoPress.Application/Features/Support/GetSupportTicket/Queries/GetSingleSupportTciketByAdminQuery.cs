using GoPress.Application.DTOs.Support;
using GoPress.Application.Features.Orders.Responses;
using MediatR;

namespace GoPress.Application.Features.Support.GetSupportTicket.Queries
{
    public class GetSingleSupportTciketByAdminQuery:IRequest<Response<SupportTicketDto>>
    {
        public int adminId { get; set; }
        public int ticketId { get; set; }
    }
}
