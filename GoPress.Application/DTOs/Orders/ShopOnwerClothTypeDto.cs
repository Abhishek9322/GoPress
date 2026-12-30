namespace GoPress.Application.DTOs.Orders
{
    public class ShopOnwerClothTypeDto
    {
        public int ClothTypeId { get; set; }
        public string ClothName { get; set; } = string.Empty;

        public decimal? Price { get; set; }
    }
}
