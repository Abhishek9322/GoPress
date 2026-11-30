using GoPress.Application.Features.Orders.Responses;
using GoPress.Application.Features.Support.SupportMessages.CreateSupportMessage.command;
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

namespace GoPress.Application.Features.Support.SupportMessages.CreateSupportMessage.commandHandler
{
    public class SendSupportMessageCommandHandler : IRequestHandler<SendSupportMessageCommand, Response<int>>
    {
        private readonly ILogger<SendSupportMessageCommandHandler> _logger;
        private readonly ISupportTicketRepository  _supportTicketRepository;
        public SendSupportMessageCommandHandler(ILogger<SendSupportMessageCommandHandler> logger, ISupportTicketRepository supportTicketRepository)
        {
            _logger = logger;
            _supportTicketRepository = supportTicketRepository;
        }
        public async Task<Response<int>> Handle(SendSupportMessageCommand request, CancellationToken cancellationToken)
        {
            _logger.LogInformation(
               "Sending support message for TicketId: {TicketId}, SenderId: {SenderId}",
               request.SupportTicketId,
               request.SenderId);

            // Validate request
            if (request.SupportTicketId <= 0 || request.SenderId <= 0)
            {
                return new Response<int>("Invalid ticket or sender ID");
            }

            if (string.IsNullOrWhiteSpace(request.Message))
            {
                return new Response<int>("Message cannot be empty");
            }

            var message = request.Message.Trim();

            if (message.Length > 2000)
            {
                return new Response<int>("Message cannot exceed 2000 characters");
            }

            // Get support ticket
            var ticket = await _supportTicketRepository.GetSupportTicketByIdAsync(request.SupportTicketId);

            if (ticket == null)
            {
                return new Response<int>("Support ticket not found");
            }

            // Check ticket status
            if (ticket.Status == SupportTicketStatusEnum.Closed)
            {
                return new Response<int>(
                    "Cannot send messages to a closed support ticket");
            }

            // Validate sender authorization
            bool isAuthorized = request.IsAdmin
                ? ticket.AssignedAdminId == request.SenderId
                : ticket.Order?.CustomerId == request.SenderId;

            if (!isAuthorized)
            {
                _logger.LogWarning(
                    "Unauthorized message attempt. SenderId: {SenderId}, TicketId: {TicketId}",
                    request.SenderId,
                    request.SupportTicketId);

                return new Response<int>(
                    "You are not authorized to access this support ticket");
            }

            // Create support message
            var currentDate = DateTime.UtcNow;

            var supportMessage = new SupportMessage
            {
                SupportTicketId = request.SupportTicketId,
                SenderId = request.SenderId,
                Message = message,
                IsRead = false,
                CreatedAt = currentDate
            };

            
            var createdMessage = await _supportTicketRepository.CreateSupportMessageAsync(supportMessage);

            _logger.LogInformation(
                "Support message {MessageId} successfully created for TicketId: {TicketId}",
                createdMessage.Id,
                request.SupportTicketId);

            return new Response<int>(
                createdMessage.Id,
                "Support message sent successfully");
        }
    }
    
}
