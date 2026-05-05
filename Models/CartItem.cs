namespace BooksSpring2026.Models
{
    public class CartItemcs
    {
        public int CartItemId { get; set; }

        public int BookId { get; set; }

        [ForeignKey("BookId")]

        public Book Book { get; set; }
        
        public string UserId { get; set; }

        [ForeignKey("UserId")]  
        public ApplicationUser ApplicationUser { get; set; }

        public int Quantity { get; set; }


        [NotMapped]
        public decimal SubTotal { get; set; }
    }
}
