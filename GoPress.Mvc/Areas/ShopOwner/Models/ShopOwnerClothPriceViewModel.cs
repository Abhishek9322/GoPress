namespace GoPress.Mvc.Areas.ShopOwner.Models
{
    public class ShopOwnerClothPriceViewModel
    {
        public int Id { get; set; }

        public int ClothTypeId { get; set; }

        public string ClothName { get; set; } = string.Empty;

        public decimal Price { get; set; }
    }
}
