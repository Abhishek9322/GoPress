using GoPress.Mvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace GoPress.Mvc.Areas.SupportMessage.Controllers
{
    [Area("SupportMessage")]
    public class SupportMessageController :Controller
    {
        private readonly ApiService _apiService;
        public SupportMessageController(ApiService apiService)
        {
            _apiService = apiService;
        }

        [HttpGet]
        public IActionResult SendSupportMessage()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult>SendSupportMessage(int ticketId)
        {
            return RedirectToAction();
        }

        [HttpGet]
        public async Task<IActionResult> GetSupportMessage(int ticketId)
        {
            return View();
        }
    }
}
