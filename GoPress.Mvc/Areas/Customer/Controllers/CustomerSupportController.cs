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
        public async Task<IActionResult> Index()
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


        //get all tickets for customer  



        //update ticket status  
    }
}
