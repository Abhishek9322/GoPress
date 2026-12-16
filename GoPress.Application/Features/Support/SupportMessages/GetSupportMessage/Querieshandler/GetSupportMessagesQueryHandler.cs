using GoPress.Application.DTOs.Support;
using GoPress.Application.Features.Orders.Responses;
using GoPress.Application.Features.Support.SupportMessages.GetSupportMessage.Queries;
using GoPress.Application.Interfaces.Repositories;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GoPress.Application.Features.Support.SupportMessages.GetSupportMessage.Querieshandler
{
    public class GetSupportMessagesQueryHandler : IRequestHandler<GetSupportMessagesQuery, Response<List<SendSupportMessageDto>>>
    {
        private readonly ISupportTicketRepository _supportTicketRepository;
        private readonly ILogger<GetSupportMessagesQueryHandler> _logger;
        public GetSupportMessagesQueryHandler(ILogger<GetSupportMessagesQueryHandler> logger,ISupportTicketRepository supportTicketRepository)
        {
             _logger = logger;
            _supportTicketRepository = supportTicketRepository;
        }
        public async Task<Response<List<SendSupportMessageDto>>> Handle(GetSupportMessagesQuery request, CancellationToken cancellationToken)
        {
            _logger.LogInformation(
                "Retrieving messages for ticket {TicketId}",
                request.TicketId);

            
            if (request.TicketId <= 0 || request.SenderId <= 0)
            {
                return new Response<List<SendSupportMessageDto>>(
                    "Invalid ticket or sender ID");
            }

            var ticket=await _supportTicketRepository.GetSupportTicketByIdAsync(request.TicketId);

            if (ticket == null)
            {
                return new Response<List<SendSupportMessageDto>>(
                    "Support ticket not found");
            }

            bool isAuthorized = request.IsAdmin
                ? ticket.AssignedAdminId == request.SenderId
                : ticket.Order?.CustomerId == request.SenderId;

            if (!isAuthorized)
            {
                _logger.LogWarning(
                    "Unauthorized message retrieval attempt. SenderId: {SenderId}, TicketId: {TicketId}",
                    request.SenderId,
                    request.TicketId);

                return new Response<List<SendSupportMessageDto>>(
                    "You are not authorized to access this support ticket");
            }

            var messages = await _supportTicketRepository.GetMessagesByTicketIdAsync(request.TicketId);

            var messageDtos = messages.Select(message => new SendSupportMessageDto
            {
                Id = message.Id,
                SupportTicketId = message.SupportTicketId,
                SenderId = message.SenderId,
                //SenderName = message.Sender?.FullName ?? "Unknown",
                Message = message.Message,
                IsRead = message.IsRead,
                CreatedAt = message.CreatedAt

            }).ToList();


            _logger.LogInformation(
                "Retrieved {MessageCount} messages for ticket {TicketId}",
                messageDtos.Count,
                request.TicketId);

            return new Response<List<SendSupportMessageDto>>(
                messageDtos,
                "Support messages retrieved successfully");
        }
    }
}
