using GoPress.Application.Features.Orders.Responses;
using GoPress.Application.Features.Support.CreateSupportTicket.Command;
using GoPress.Application.Interfaces.Repositories;
using GoPress.Domain.Entities;
using GoPress.Domain.Enums;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoPress.Application.Features.Support.CreateSupportTicket.CommandHandler
{
    public class DeleteCsutomerSupportTicketCommandHandler : IRequestHandler<DeleteCsutomerSupportTicketCommand, Response<string>>
    {
        private readonly ILogger<DeleteCsutomerSupportTicketCommandHandler> _logger;
        private readonly ISupportTicketRepository _supportTicketRepository;
        public DeleteCsutomerSupportTicketCommandHandler(ILogger<DeleteCsutomerSupportTicketCommandHandler> logger,ISupportTicketRepository supportTicketRepository)
        {
            _logger = logger;
            _supportTicketRepository = supportTicketRepository;
        }
        public async Task<Response<string>> Handle(DeleteCsutomerSupportTicketCommand request, CancellationToken cancellationToken)
        {
            _logger.LogInformation(
                "Deleting support ticket {TicketId} Customer {CustomerId} ",
                request.ticketId,request.CustomerId);

            if (request.ticketId <= 0)
            {
                return new Response<string>(null,"Invalid ticket ID");
            }

            var ticket = await _supportTicketRepository.GetSupportTicketByIdAsync(request.ticketId);

            if (ticket == null)
            {
                return new Response<string>(null, "Support ticket not found");
            }
            if (ticket.Status != SupportTicketStatusEnum.Open)
            {
                return new Response<string>(
                    null,
                    "Only Open Ticket Can Be Deleted");
            }
            _logger.LogInformation(
                                "Customer {CustomerId} requested deletion of Ticket {ticketId}",
                     request.CustomerId,
                      request.ticketId);

            await _supportTicketRepository.DeleteAsync(ticket);


            _logger.LogInformation(
                "Ticket {ticketId} deleted successfully",
               request.ticketId);

            return new Response<string>(
                "Success",
                "Tciket Deleted Successfully");

        }
    }
}
