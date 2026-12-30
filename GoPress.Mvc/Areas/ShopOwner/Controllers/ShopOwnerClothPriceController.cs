using GoPress.Mvc.Areas.ShopOwner.Models;
using GoPress.Mvc.Models.Responses;
using GoPress.Mvc.Services;
using Microsoft.AspNetCore.Mvc;

namespace GoPress.Mvc.Areas.ShopOwner.Controllers
{
    [Area("ShopOwner")]
    public class ShopOwnerClothPriceController : Controller
    {
        private readonly ApiService _apiService;
        public ShopOwnerClothPriceController(ApiService apiService)
        {
            _apiService = apiService;
        }
        [HttpGet]
        public async Task<IActionResult> GetClothPrice()
        {
            var response = await _apiService.GetAsync<Response<List<ShopOwnerClothPriceViewModel>>>
            (
                "api/ShopOwner/ClothPrice/my-price-list"

            );

            if (response == null || !response.Succeeded ||
                response.Data == null)
            {
                TempData["Error"] = response?.Message ??
                                    "Unable to load cloth prices.";

                return View(new List<ShopOwnerClothPriceViewModel>());
            }

            return View(response.Data);
        }


        [HttpGet]
        public async Task<IActionResult> GetAllClothType()
        {
            var response = await _apiService.GetAsync<Response<List<ClothTypeViewModel>>>
                (
                "api/ShopOwner/ClothPrice/ClothType"
                );

            if (response == null || !response.Succeeded ||response.Data == null)
            {
                TempData["Error"] = response?.Message ?? "Unable to load cloth types.";
                return View(new List<ClothTypeViewModel>());
            }

            return View(response.Data);
        }

        [HttpGet]
        public IActionResult AddNewClothtype()
        {
            var model = new AddClothtypeViewModel();
            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddNewClothtype(AddClothtypeViewModel model)
        {

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var response = await _apiService.PostAsync<AddClothtypeViewModel, Response<string>>
            (
                "api/ShopOwner/ClothPrice/AddCloth-Type", model
            );

            if (response == null)
            {
                ModelState.AddModelError(string.Empty, "Unable to add cloth type.");
                return View(model);
            }
            TempData["Success"] = response.Message;
            return RedirectToAction(nameof(GetAllClothType));
        }

        [HttpGet]
        public async Task<IActionResult> AddClothPrice()
        {
            var model = new AddClothPriceViewModel();

            await LoadClothTypes(model);

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddClothPrice(AddClothPriceViewModel model)
        {

            if (!ModelState.IsValid)
            {
                await LoadClothTypes(model);
                return View(model);
            }

            var response = await _apiService.PostAsync<AddClothPriceViewModel,Response<string>>
            (
                "api/ShopOwner/ClothPrice/Cloth-price",model
            );

            if (response == null)
            {
                ModelState.AddModelError(string.Empty,"Unable to add cloth price.");
                await LoadClothTypes(model);
                return View(model);
            }

            if (!response.Succeeded)
            {
                ModelState.AddModelError(string.Empty,response.Message ?? "Unable to add cloth price.");
                await LoadClothTypes(model);
                return View(model);
            }

            TempData["Success"] = response.Message;
            return RedirectToAction(nameof(GetClothPrice));
        }

        private async Task LoadClothTypes(AddClothPriceViewModel model)
        {
            var response = await _apiService.GetAsync<Response<List<ClothTypeViewModel>>>
            (
                "api/ShopOwner/ClothPrice/ClothType"
            );

            model.ClothTypes = response?.Data ?? new List<ClothTypeViewModel>();
        }
    }
}
