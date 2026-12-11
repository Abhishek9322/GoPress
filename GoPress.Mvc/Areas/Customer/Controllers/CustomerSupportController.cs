using GoPress.Mvc.Areas.Customer.Models;
using GoPress.Mvc.Models.Responses;
using GoPress.Mvc.Services;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;

namespace GoPress.Mvc.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class CustomerSupportController : Controller
    {
        private readonly ApiService _apiService;
        public CustomerSupportController(ApiService apiService)
        {
            _apiService = apiService;
        }

        [HttpGet]
        public IActionResult Help()
        {
            return View();
        }

        //create ticket

        [HttpGet]
        public IActionResult CreateSupportTicket()
        {
            return View(new CreateSupportTicketViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateSupportTicket(CreateSupportTicketViewModel model)
        {
            if(!ModelState.IsValid)
            {
                return View(model);
            }

            var response = await _apiService.PostAsync<CreateSupportTicketViewModel, Response<int>>
                (
                "api/customer/Support/Create-Ticket", model
                );
            if (response == null || response.Data <= 0)
            {
                TempData["Error"] = response?.Message?? "Unable to create support ticket. Please try again.";

                return View(model);
            }

            TempData["Success"] =$"Support ticket created successfully. Ticket ID: {response.Data}";

            return RedirectToAction(nameof(CreateSupportTicket));
        }


        //get tickket info 

        [HttpGet]
        public async Task<IActionResult> GetAllCustomerSupportTicket()
        {
            var response = await _apiService.GetAsync<Response<List<SupportTicketViewModel>>>
                (
                "api/customer/Support/Get-All-Tickets"
                );
            if(response == null || !response.Succeeded)
            {
                TempData["Error"] = response?.Message ?? "Unable to retrieve support tickets. Please try again.";
                return View(new List<SupportTicketViewModel>());
            }

            TempData["Success"] = "Support tickets retrieved successfully.";
            return View(response.Data);
        }

      

        [HttpGet]
        public async Task<IActionResult> GetCustomerSupportTicketDetails(int ticketId)
        {
            var response = await _apiService.GetAsync<Response<SupportTicketViewModel>>
                (
                $"api/customer/Support/{ticketId}/Get-byId"
                );
            if (response == null || !response.Succeeded)
            {
                TempData["Error"] = response?.Message ?? "Unable to retrieve support tickets. Please try again.";
                return View(new SupportTicketViewModel());
            }

            TempData["Success"] = "Support tickets retrieved successfully.";
            return View(response.Data);
        }

        //delete ticket status  
        // DELETE SUPPORT TICKET

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCsutomerSupportTicket(int ticketId)
        {
            if (ticketId <= 0)
            {
                TempData["Error"] = "Invalid support ticket ID.";
                return RedirectToAction(nameof(GetAllCustomerSupportTicket));
            }

            var response = await _apiService.DeleteAsync<Response<string>>
            (
                $"api/customer/Support/{ticketId}/Delete-Ticket"
            );

            if (response == null || !response.Succeeded)
            {
                TempData["Error"] = response?.Message
                    ?? "Unable to delete support ticket. Please try again.";

                return RedirectToAction(
                    nameof(GetCustomerSupportTicketDetails),
                    new { ticketId }
                );
            }

            TempData["Success"] = "Support ticket deleted successfully.";

            return RedirectToAction(nameof(GetAllCustomerSupportTicket));
        }
    }
}
