using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using MyWebsite2.Models;

namespace MyWebsite2.Controllers
{
    public class HomeController : Controller
    {
        // In-memory list of books
        private static List<Book> _books = new List<Book>
        {
            new Book { Id = 1, Title = "Book One", Price = 9.99m, ImagePath = "~/Media/Images/book1.jpg" },
            new Book { Id = 2, Title = "Book Two", Price = 12.50m, ImagePath = "~/Media/Images/book2.jpg" },
            new Book { Id = 3, Title = "Book Three", Price = 8.99m, ImagePath = "~/Media/Images/book3.jpg" },
            new Book { Id = 4, Title = "Book Four", Price = 7.50m, ImagePath = "~/Media/Images/book4.jpg" },
            new Book { Id = 5, Title = "Book Five", Price = 10.00m, ImagePath = "~/Media/Images/book5.jpg" },
            new Book { Id = 6, Title = "Book Six", Price = 14.00m, ImagePath = "~/Media/Images/book6.jpg" },
            new Book { Id = 7, Title = "Book Seven", Price = 11.25m, ImagePath = "~/Media/Images/book7.jpg" },
            new Book { Id = 8, Title = "Book Eight", Price = 6.75m, ImagePath = "~/Media/Images/book8.jpg" },
        };

        // Helper method to get cart from TempData or create new one
        private List<Book> GetCart()
        {
            if (TempData["Cart"] == null)
                TempData["Cart"] = new List<Book>();
            return TempData["Cart"] as List<Book>;
        }

        // Helper method to get rent cart from TempData or create new one
        private List<Book> GetRentCart()
        {
            if (TempData["RentCart"] == null)
                TempData["RentCart"] = new List<Book>();
            return TempData["RentCart"] as List<Book>;
        }

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult SearchBook(string q)
        {
            var results = _books.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(q))
            {
                results = results.Where(b => b.Title.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            return View(results.ToList());
        }

        public ActionResult RentBook(string q)
        {
            var results = _books.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(q))
            {
                results = results.Where(b => b.Title.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            return View(results.ToList());
        }

        [HttpPost]
        public ActionResult AddToCart(int id)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            if (book == null)
                return HttpNotFound();

            var cart = GetCart();
            cart.Add(book);
            TempData["Cart"] = cart;

            return RedirectToAction("Cart");
        }

        public ActionResult Cart()
        {
            var cart = GetCart();
            TempData["Cart"] = cart; // Persist the cart data
            return View(cart);
        }

        [HttpPost]
        public ActionResult Buy()
        {
            var cart = GetCart();
            if (cart == null || !cart.Any())
            {
                return RedirectToAction("Cart");
            }

            var cartCopy = new List<Book>(cart);
            TempData.Remove("Cart"); // Clear cart after purchase
            return View(cartCopy);
        }

        [HttpPost]
        public ActionResult AddToRent(int id)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            if (book == null)
                return HttpNotFound();

            var rentCart = GetRentCart();
            rentCart.Add(book);
            TempData["RentCart"] = rentCart;

            return RedirectToAction("RentCart");
        }

        public ActionResult RentCart()
        {
            var rentCart = GetRentCart();
            TempData["RentCart"] = rentCart; // Persist the rent cart data
            return View(rentCart);
        }

        [HttpPost]
        public ActionResult RentConfirm()
        {
            var rentCart = GetRentCart();
            if (rentCart == null || !rentCart.Any())
            {
                return RedirectToAction("RentCart");
            }

            var rentCartCopy = new List<Book>(rentCart);
            TempData.Remove("RentCart"); // Clear rent cart after rental
            return View(rentCartCopy);
        }

        [HttpPost]
        public ActionResult RemoveFromCart(int index)
        {
            var cart = GetCart();
            if (index >= 0 && index < cart.Count)
            {
                cart.RemoveAt(index);
                TempData["Cart"] = cart;
            }

            return RedirectToAction("Cart");
        }

        [HttpPost]
        public ActionResult RemoveFromRent(int index)
        {
            var rentCart = GetRentCart();
            if (index >= 0 && index < rentCart.Count)
            {
                rentCart.RemoveAt(index);
                TempData["RentCart"] = rentCart;
            }

            return RedirectToAction("RentCart");
        }
    }
}