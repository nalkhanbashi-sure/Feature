// naif
namespace MyShop.Models
{
    public class ShoppingCartViewModel
    {
        public List<ShoppingCartItem> CartItems { get; set; }
        public decimal? ShoppingCartTotal { get; set; }
        public int? TotalQuantity { get; set; }
    }
}
