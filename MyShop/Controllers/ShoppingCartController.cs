// naif
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using MyShop.Models;
using Microsoft.AspNetCore.Http;

namespace MyShop.Controllers
{
    public class ShoppingCartController : Controller
    {
        private readonly ShopContext _context;
        private List<ShoppingCartItem> _cartItems;

        public ShoppingCartController(ShopContext context)
        {
            _context = context;
            _cartItems = new List<ShoppingCartItem>();
        }

        public IActionResult Index()
        {
            return View();
        }
        public IActionResult AddToCart(int Id)
        {
            var bicycleToAdd = _context.Bicycles.Find(Id);

            var cartItems = HttpContext.Session.Get<List<ShoppingCartItem>>("Cart") ?? new List<ShoppingCartItem>();

            var existingCartItem = cartItems.FirstOrDefault(item => item.Bicycle.Id == Id);

            if (existingCartItem != null)
            {
                existingCartItem.Quantity++;
            }
            else
            {
                cartItems.Add(new ShoppingCartItem
                {
                    Bicycle = bicycleToAdd,
                    Quantity = 1
                });
            }

            HttpContext.Session.Set("Cart", cartItems);

            return RedirectToAction("ViewCart");
        }
        public IActionResult ViewCart()
        {
            var cartItems = HttpContext.Session.Get<List<ShoppingCartItem>>("Cart") ?? new List<ShoppingCartItem>();


            var cartViewModel = new ShoppingCartViewModel
            {
                CartItems = cartItems,
                ShoppingCartTotal = cartItems.Sum(item => item.Bicycle.Price * item.Quantity),
            };
            return View(cartViewModel);
        }

        public IActionResult RemoveFromCart(int Id)
        {
            var cartItems = HttpContext.Session.Get<List<ShoppingCartItem>>("Cart") ?? new List<ShoppingCartItem>();
            var itemToRemove = cartItems.FirstOrDefault(item => item.Bicycle.Id == Id);
            if (itemToRemove != null)
            {
                if (itemToRemove.Quantity > 1)
                {
                    itemToRemove.Quantity--;
                }
                else
                {
                    cartItems.Remove(itemToRemove);
                }

            }
            HttpContext.Session.Set("Cart", cartItems);
            return RedirectToAction("ViewCart");
        }
        public IActionResult PurchaseItems()
        {
            var cartItems = HttpContext.Session.Get<List<ShoppingCartItem>>("Cart") ?? new List<ShoppingCartItem>();

            foreach (var item in cartItems)
            {
                _context.Perchases.Add(new Perchase
                {
                    BicycleId = item.Bicycle.Id,
                    Quantity = item.Quantity,
                    PurchaseDate = DateTime.Now,
                    Total = item.Bicycle.Price * item.Quantity
                });
            } 
            _context.SaveChanges();
            HttpContext.Session.Set("Cart", new List<ShoppingCartItem>());
         
            return RedirectToAction("Index","Home");
        }
    }
}