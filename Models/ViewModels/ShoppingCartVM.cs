namespace BooksSpring2026.Models.ViewModels
{
    public class ShoppingCartVM
    {
        public IEnumerable<CartItem> CartItems { get; set; }

        public Order Order { get; set; }
    }
}
