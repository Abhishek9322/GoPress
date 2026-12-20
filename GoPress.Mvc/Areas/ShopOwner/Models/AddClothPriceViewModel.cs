using System.ComponentModel.DataAnnotations;

namespace GoPress.Mvc.Areas.ShopOwner.Models
{
    public class AddClothPriceViewModel
    {
        [Required(ErrorMessage = "Please select cloth type.")]
        //[Range(1, int.MaxValue, ErrorMessage = "Please select a valid cloth type.")]
        public int ClothTypeId { get; set; }

        [Required(ErrorMessage = "Please enter price.")]
        [Range(typeof(decimal), "0.01", "999999")]
        public decimal Price { get; set; }

        public List<ClothTypeViewModel> ClothTypes { get; set; }= new List<ClothTypeViewModel>();
    }
}
