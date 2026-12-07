using GoPress.Mvc.Areas.Admin.Models;
using GoPress.Mvc.Areas.Customer.Models;
using GoPress.Mvc.Models.Responses;
using GoPress.Mvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace GoPress.Mvc.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AdminSupportController : Controller
    {
        private readonly ApiService _apiService;
        public AdminSupportController(ApiService apiService)
        {
            _apiService = apiService;
        }

        [HttpGet]
        public async Task<IActionResult> Support()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAdminSupportTicket()
        {
            var response = await _apiService.GetAsync<Response<List<AdminSupportTicketViewModel>>>
                (
                "api/admin/support/Get-All-Tiket"
                );
            if (response == null || !response.Succeeded)
            {
                TempData["Error"] = response?.Message ?? "Unable to retrieve support tickets. Please try again.";
                return View(new List<AdminSupportTicketViewModel>());
            }

            TempData["Success"] = "Support tickets retrieved successfully.";
            return View(response.Data);
        }


        [HttpGet]
        public async Task<IActionResult> GetTciketDetails(int ticketId)
        {
            var response = await _apiService.GetAsync<Response<List<AdminSupportTicketViewModel>>>
                (
                $"api/admin/support/{ticketId}/Ticket-Details"
                );
            if (response == null || !response.Succeeded)
            {
                TempData["Error"] = response?.Message ?? "Unable to retrieve support tickets. Please try again.";
                return View(new List<AdminSupportTicketViewModel>());
            }

            TempData["Success"] = "Support tickets retrieved successfully.";
            return View(response.Data);

        }
    }
}
