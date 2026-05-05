using BooksSpr2026_sec02.Models;
using BooksSpring2026.Data;
using BooksSpring2026.Models;
using BooksSpring2026.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace BooksSpring2026.Areas.Customer.Controllers
{
    [Authorize]

    [Area("Customer")]
    public class CartItemController : Controller
    {
        private readonly BooksDbContext _dbContext;


        public CartItemController(BooksDbContext dbContext)
        {

            _dbContext = dbContext;
        }


        public IActionResult Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var cartItemsList = _dbContext.CartItems.Where(c => c.UserId == userId).Include(c => c.Book);

            ShoppingCartVM shoppingCartVM = new ShoppingCartVM
            {
                CartItems = cartItemsList,
                Order = new Order()


            };

            foreach (var cartItem in shoppingCartVM.CartItems)
            {
                cartItem.SubTotal = cartItem.Quantity * cartItem.Book.Price;

                shoppingCartVM.Order.OrderTotal += cartItem.subtotal;
            }


            return View(shoppingCartVM);
        }

        public IActionResult IncrementByOne(int id)
        {
            CartItem cartItem = _dbContext.CartItems.Find(id);

            cartItem.Quantity++;

            _dbContext.Update(cartItem);
            _dbContext.SaveChanges();

            return RedirectToAction("Index");
        }

        public IActionResult DecrementByOne(int id)
        {
            CartItem cartItem = _dbContext.CartItems.Find(id);

            if (cartItem.Quantity <= 1)
            {
                _dbContext.CartItems.Remove(cartItem);
                _dbContext.SaveChanges();
            }
            else
            {
                cartItem.Quantity--;

                _dbContext.Update(cartItem);
                _dbContext.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        public IActionResult RemoveFromCart(int id)
        {
            CartItem cartItem = _dbContext.CartItems.Find(id);

            _dbContext.CartItems.Remove(cartItem);
            _dbContext.SaveChanges();

            return RedirectToAction("Index");
        }
        public IActionResult ReviewOrder()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var user = _dbContext.ApplicationUsers.Find(userId);

            var cartItemsList = _dbContext.CartItems.Where(c => c.UserId == userId).Include(c => c.Book);

            ShoppingCartVM.CartItems = cartItemsList;


            ShoppingCartVM shoppingCartVM = new ShoppingCartVM
            {
                CartItems = cartItemsList,

                Order = new Order()
                {

                    CustomerName = user.Name,
                    StreetAddress = user.StreetAddress,
                    City = user.City,
                    State = user.State,
                    PostalCode = user.PostalCode,
                    Phone = user.PhoneNumber
                }

            };

           

            foreach (var cartItem in shoppingCartVM.CartItems)
            {
                cartItem.SubTotal = cartItem.Book.Price * cartItem.Quantity;

                shoppingCartVM.Order.OrderTotal += cartItem.SubTotal;
            }





            return View(shoppingCartVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ReviewOrder(ShoppingCartVM shoppingCartVM)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            //var user = _dbContext.ApplicationUsers.Find(userId);
            var cartItemsList = _dbContext.CartItems.Where(c => c.UserId == uiserId).Include(c => c.Book);

            shoppingCartVM.CartItems.cartItemsList;

            if(!ModelState.IsValid)
            {
                return ErrorViewModel("reviewOrder", shoppingCartVM);

            }

            foreach (var cartItem in shoppingCartVM.CartItems)
            {
                cartItem.SubTotal = cartItem.Book.Price * cartItem.Quantity;

                shoppingCartVM.Order.OrderTotal += cartItem.SubTotal;
            }


            shoppingCartVM.Order.ApplicationUserId = userId;
            shoppingCartVM.Order.OrderDate = DateOnly.FromDateTime(DateTime.Now);
            shoppingCartVM.Order.OrderStatus = "Pending";
            shoppingCartVM.Order.PaymentStatus = "Pending";

            _dbContext.Orders.Add(shoppingCartVM.Order);
            _dbContext.SaveChanges();


            foreach(var eachCartItem in shoppingCartVM.CartItems)
            {
                OrderDetail orderDetail = new OrderDetail
                {
                    OrderId = shoppingCartVM.Order.OrderId,
                    BookId = eachCartItem.BookId,
                    Quantity = eachCartItem.Quantity,
                    Price = eachCartItem.Book.Price

                };
                _dbContext.OrderDetails.Add(orderDetail);
            }
            _dbContext.SaveChanges();

            return RedirectToAction("OrderConfirmation", new { id = shoppingCartVM.Order.OrderId});
        }

        public IActionResult OrderConfirmation(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            List<CartItem> listOfCartItems = _dbContext.CartItems.ToList().Where(c =>
                c.UserId == userId).ToList();

            _dbContext.CartItems.RemoveRange(listOfCartItems);
            _dbContext.SaveChanges();

            return View(id);
        }

    }
}
