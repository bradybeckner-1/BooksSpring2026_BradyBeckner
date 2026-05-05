using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace BooksSpring2026.Models
{
    public class Category
    {
        public int CategoryID { get; set; }
       
        [DisplayName("Category Name: ")]
        [Required(ErrorMessage ="Category Name MUST be provided")]
        public string Name { get; set; }
        
        [DisplayName("Category Description: "),
        Required(ErrorMessage = "Description MUST be provided")]
        
        public string Description { get; set; }


    }
}
