using GoPress.Application.Features.Orders.Responses;
using GoPress.Application.Features.Support.CreateSupportTicket.Command;
using GoPress.Application.Interfaces.Repositories;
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
    public class UpdateSupportTicketStatusCommandHandler : IRequestHandler<UpdateSupportTicketStatusCommand, Response<bool>>
    {
        private readonly ISupportTicketRepository _supportTicketRepository;
        private readonly ILogger<UpdateSupportTicketStatusCommandHandler> _logger;

        public UpdateSupportTicketStatusCommandHandler(ISupportTicketRepository supportTicketRepository,ILogger<UpdateSupportTicketStatusCommandHandler> logger)
        {
            _logger = logger;
            _supportTicketRepository = supportTicketRepository;
        }
        public async Task<Response<bool>> Handle(UpdateSupportTicketStatusCommand request, CancellationToken cancellationToken)
        {
            _logger.LogInformation(
                 "Updating support ticket {TicketId} to status {Status}",
                 request.TicketId,
                 request.status);

          
            if (request.TicketId <= 0)
            {
                return new Response<bool>(false, "Invalid ticket ID");
            }

          
            if (!Enum.IsDefined(typeof(SupportTicketStatusEnum), request.status))
            {
                return new Response<bool>(false, "Invalid support ticket status");
            }

         
            var ticket = await _supportTicketRepository.GetSupportTicketByIdAsync(request.TicketId);

            if (ticket == null)
            {
                return new Response<bool>(false, "Support ticket not found");
            }

          
            var currentDate = DateTime.UtcNow;

            ticket.Status = request.status;
            ticket.UpdatedAt = currentDate;

            switch (request.status)
            {
                case SupportTicketStatusEnum.Resolved:

                    ticket.ResolvedAt = currentDate;
                    ticket.ClosedAt = null;
                    break;

                case SupportTicketStatusEnum.Closed:

                    ticket.ResolvedAt ??= currentDate;
                    ticket.ClosedAt = currentDate;
                    break;

                default:

                    ticket.ResolvedAt = null;
                    ticket.ClosedAt = null;
                    break;
            }

            // Save Changes
            await _supportTicketRepository.UpdateAsync(ticket);

            _logger.LogInformation(
                "Support ticket {TicketId} successfully updated to {Status}",
                request.TicketId,
                request.status);

            return new Response<bool>(
                true,
                "Support ticket status updated successfully");

        }
    }
}
