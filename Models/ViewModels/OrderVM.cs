namespace BooksSpring2026.Models.ViewModels
{
    public class OrderVM
    {
        public OrderVM Order { get; set; }

        public IEnumerable<OrderDetail> OrderDetails { get; set; }
    }
}
