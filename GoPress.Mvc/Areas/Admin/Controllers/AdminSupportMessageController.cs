using GoPress.Mvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace GoPress.Mvc.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AdminSupportMessageController : Controller
    {
        private readonly ApiService _apiService;
        public AdminSupportMessageController(ApiService apiService)
        {
            _apiService = apiService;
        }


        public IActionResult SendAdminSupportMessage()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendAdminSupportMessage(int ticketId)
        {
            return RedirectToAction();
        }

        [HttpGet]
        public async Task<IActionResult> getAdminSupportTicketMessage(int ticketId)
        {
            return View();
        }
    }
}
