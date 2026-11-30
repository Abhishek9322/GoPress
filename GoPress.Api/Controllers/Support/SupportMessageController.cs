using GoPress.Api.Extensions;
using GoPress.Application.DTOs.Support;
using GoPress.Application.Features.Support.CreateSupportTicket.Command;
using GoPress.Application.Features.Support.SupportMessages.CreateSupportMessage.command;
using GoPress.Application.Features.Support.SupportMessages.GetSupportMessage.Queries;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GoPress.Api.Controllers.Support
{
    [Route("api/support/massage")]
    [ApiController]
    [Authorize(Roles = "Customer,Admin")]
    public class SupportMessageController : ControllerBase
    {
        private readonly IMediator _mediator;
        public SupportMessageController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("Send")]
        public async Task<IActionResult> SendMessage(
           [FromBody] SendSupportMessageDto request)
        {
            var currentUser = User.GetCurrentUser();

            var isAdmin = User.IsInRole("Admin");
            var response = await _mediator.Send(new SendSupportMessageCommand
            {
                SupportTicketId = request.SupportTicketId,
                Message = request.Message,
                SenderId = currentUser.UserId,
                IsAdmin = isAdmin

            });
            if (!response.Succeeded)
            {
                return BadRequest(response);
            }
            return Ok(response);
        }


        [HttpGet("Get-Message/{ticketId}")]
        public async Task<IActionResult> GetMessage(int ticketId)
        {
            var currentUser = User.GetCurrentUser();

            var isAdmin = User.IsInRole("Admin");

            var response = await _mediator.Send(new GetSupportMessagesQuery
            {
                TicketId = ticketId,
                SenderId = currentUser.UserId,
                IsAdmin = isAdmin
            });

            if(!response.Succeeded)
            {
                return BadRequest(response);
            }
            return Ok(response);
        } 
            
    }
}
