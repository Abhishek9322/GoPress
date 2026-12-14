using GoPress.Mvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace GoPress.Mvc.Areas.SupportMessage.Controllers
{
    [Area("SupportMessage")]
    public class CustomerSupportMessageController : Controller
    {
        private readonly ApiService _apiService;
        public CustomerSupportMessageController(ApiService apiService)
        {
            _apiService = apiService;
        }
        [HttpGet]
        public IActionResult SendSupportMessage()
        {
            return View();
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> SendSupportMessage(int ticketId)
        {
            return RedirectToAction();
        }

        [HttpGet]
        public async Task<IActionResult> GetSupportMessage()
        {
            return View();
        }
    }
}
