using AspNetCoreGeneratedDocument;
using GoPress.Mvc.Areas.Admin.Models;
using GoPress.Mvc.Areas.Customer.Models;
using GoPress.Mvc.Models.Responses;
using GoPress.Mvc.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GoPress.Mvc.Areas.Customer.Controllers
{
    [Area("Customer")]
    [Authorize(Roles = "Customer")]
    public class CustomerSupportMessagesController : Controller
    {
        private readonly ApiService _apiService;
        public CustomerSupportMessagesController(ApiService apiService)
        {
            _apiService = apiService;
        }
        //public IActionResult SendCustomerSupportMessage()
        //{
        //    return View();
        //}

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendCustomerSupportMessage(SupportCustomerMessagePageViewModel model)
        {
            if (model.TicketId <= 0)
            {
                return BadRequest("Invalid Ticket ID.");
            }

            if (!ModelState.IsValid)
            {
                return RedirectToAction(nameof(getCustomerSupportTicketMessage),
                    new { ticketId = model.TicketId });
            }

            var request = new
            {
                SupportTicketId = model.TicketId,
                Message = model.NewMessage.Message
                
            };

            var response = await _apiService.PostAsync<object,Response<int>>
                (
                "api/support/massage/Send", request
                );

            if (response == null || !response.Succeeded)
            {
                TempData["Error"] = response?.Message?? "Unable to send message.";
            }
            else
            {
                TempData["Success"] = "Message sent successfully.";
            }

            return RedirectToAction(
                nameof(getCustomerSupportTicketMessage),
                new { ticketId = model.TicketId });
        }

        [HttpGet]
        public async Task<IActionResult> getCustomerSupportTicketMessage(int ticketId)
        {
            if (ticketId <= 0)
            {
                return BadRequest("Invalid Ticket ID.");
            }

            var response = await _apiService.GetAsync<
                Response<List<SupportCustomerMessageViewModel>>>(
                $"api/support/massage/Get-Message/{ticketId}");

            if (response == null || !response.Succeeded)
            {
                TempData["Error"] = response?.Message
                    ?? "Unable to load support messages.";

                return RedirectToAction("getCustomerSupportTicketMessage", "SupportTicket");
            }

            var model = new SupportCustomerMessagePageViewModel
            {
                TicketId = ticketId,
                Messages = response.Data ?? new List<SupportCustomerMessageViewModel>(),
                NewMessage = new SendSupportCustomerMessageViewModel
                {
                    SupportTicketId = ticketId
                }
            };

            return View(model);
        }
    }
}
