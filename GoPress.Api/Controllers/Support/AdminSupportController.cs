using GoPress.Api.Extensions;
using GoPress.Application.Features.Support.CreateSupportTicket.Command;
using GoPress.Application.Features.Support.CreateSupportTicket.CommandHandler;
using GoPress.Application.Features.Support.GetSupportTicket.Queries;
using GoPress.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GoPress.Api.Controllers.Support
{
    [Route("api/admin/support")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminSupportController : ControllerBase
    {
        private readonly IMediator _mediator;
        public AdminSupportController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("Get-All-Tiket")]
        public async Task<IActionResult> GetAllAdminTicket()
        {
            var response = await _mediator.Send(new GetAllAdminSupportTicketQuery());
            if (response == null)
            {
                return BadRequest(response);
            }
            return Ok(response);
        }

        //get details of ticket

        [HttpGet("{ticketId}/Ticket-Details")]
        public async Task<IActionResult> GetTicketDetails(int ticketId)
        {
            var currentUser = User.GetCurrentUser();

            var response = await _mediator.Send(new GetSingleSupportTciketByAdminQuery
            {
                adminId = currentUser.UserId,
                ticketId = ticketId
            });

            if (response.Data == null)
            {
                return BadRequest(response);
            }

            return Ok(response);


        }

        //===============

        [HttpGet("Get-Tickets-By-Status")]
        public async Task<IActionResult> GetTicketByStatus([FromQuery] SupportTicketStatusEnum support)
        {
            var response = await _mediator.Send(new GetSupportTicketsByStatusQuery
            {
                Status = support
            });

            if (response == null)
            {
                return BadRequest(response);
            }
            return Ok(response);
        }


        [HttpPut("Update-Ticket-Status")]
        public async Task<IActionResult> UpdateTicketStatus([FromBody] UpdateSupportTicketStatusCommand request)
        {

            var response = await _mediator.Send(request);

            if (!response.Data)
            {
                return BadRequest(response);
            }

            return Ok(response);
        }
    }
}
