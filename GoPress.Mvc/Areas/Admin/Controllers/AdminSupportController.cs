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
            var response = await _apiService.GetAsync<Response<AdminSupportTicketViewModel>>
                (
                $"api/admin/support/{ticketId}/Ticket-Details"
                );
            if (response == null || !response.Succeeded)
            {
                TempData["Error"] = response?.Message ?? "Unable to retrieve support tickets. Please try again.";
                return View(new AdminSupportTicketViewModel());
            }

            TempData["Success"] = "Support tickets retrieved successfully.";
            return View(response.Data);

        }


        //=========================================================================
        //[HttpGet]
        //public async Task<IActionResult> GetAllAdminSupportTicket(SupportTicketStatusEnumViewModel? support)
        //{
        //    if (support.HasValue)
        //    {
        //        var response = await _apiService.GetAsync<Response<List<AdminSupportTicketViewModel>>>
        //        (
        //            $"api/admin/support/Get-Tickets-By-Status?support={(int)support.Value}"
        //        );

        //        if (response == null || !response.Succeeded)
        //        {
        //            TempData["Error"] = "Unable to retrieve support tickets.";
        //            return View(new List<AdminSupportTicketViewModel>());
        //        }

        //        ViewBag.SelectedStatus = support;
        //        return View(response.Data);
        //    }

        //    var allTickets = await _apiService.GetAsync<Response<List<AdminSupportTicketViewModel>>>
        //    (
        //        "api/admin/support/Get-All-Tiket"
        //    );

        //    if (allTickets == null || !allTickets.Succeeded)
        //    {
        //        TempData["Error"] = "Unable to retrieve support tickets.";
        //        return View(new List<AdminSupportTicketViewModel>());
        //    }

        //    ViewBag.SelectedStatus = null;

        //    return View(allTickets.Data);
        //}

          

        //500 error debug 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateSupportTiccketStatusAdmin(UpdateSupportTicketStatusViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Invalid ticket status details.";
                return RedirectToAction(nameof(Support));
            }

            var response = await _apiService.PutAsync<UpdateSupportTicketStatusViewModel,Response<bool>>
                (
                "api/admin/support/Update-Ticket-Status", model
                );

            if (response == null || !response.Succeeded || !response.Data)
            {
                TempData["Error"] = response?.Message ?? "Unable to update ticket status.";
                return RedirectToAction(nameof(Support));
            }
            TempData["Success"] = "Ticket status updated successfully.";

            return RedirectToAction(nameof(GetAllAdminSupportTicket));
        }

    }
}
