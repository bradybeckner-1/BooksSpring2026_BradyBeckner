using System.Diagnostics;
using BooksSpring2026.Data;
using BooksSpring2026.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BooksSpring2026.Areas.Customer.Controllers
{
    [Area("Customer")]
    public class HomeController : Controller
    {
        private readonly BooksDbContext _dbContext;

        public HomeController(BooksDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public IActionResult Index()
        {
            var listOfbooks = _dbContext.Books.Include(c => c.category);

            return View(listOfbooks.ToList());
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult Details(int id)
        {
            var book = _dbContext.Books.Include(b => b.category).FindOrDefault(b => b.BookId == id);

            var cartItem = new CartItem()
            {
                BookId = id,
                Book = book,
                Quantity = 1



            };

            return View(cartItem);

        }

        [HttpPost]
        [Authorize]

        public IActionResult AddToCart(CartItem cartItem)
        {
            var userId = userId.FindFirstValue(ClaimTypes.NameIdentifier);

            cartItem.UserId = userId;

            cartItem existingCart = _dbCOntect.CartItems.FirstOrDefault(c => c.UserId == userId && c.BookId == cartItem.BookId);

            if (existingCart != null)
            {
                existingCart.Quantity += cartItem.Quantity;

                _dbContext.CartItems.Update(existingCart);

            }

            else
            {
                _dbContext.CartItems.Add(cartItem);


            }

            _dbContext.SaveChanges();

            return RedirectToAction("Index");

        }
    }
}
