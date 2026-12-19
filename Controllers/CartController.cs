using Microsoft.AspNetCore.Mvc;
using UKWShop.DAL;
using UKWShop.Infrastructure;
using UKWShop.Models;

namespace UKWShop.Controllers
{
    public class CartController : Controller
    {
        FilmsContext db;
        CartManager cartManager;
        public CartController(FilmsContext db)
        {
            this.db = db;
            cartManager = new();
        }

        public IActionResult Index()
        {
            var cart = cartManager.GetCartItems(HttpContext.Session);

            ViewBag.total = cartManager.GetCartValue(HttpContext.Session);

            return View(cart);
        }

        public IActionResult AddToCart(int id)
        {
            cartManager.AddToCart(HttpContext.Session, id, db);

            //Gdy nie dajemy drugiego argumentu, domyślnie przekierowuje do akcji Index w tym samym kontrolerze
            return RedirectToAction("Index");
        }

        public IActionResult RemoveFromCart(int id)
        {
            var (quantity, value) = cartManager.RemoveFromCart(HttpContext.Session, id);

            var model = new RemoveItemViewModel()
            {
                itemId = id,
                itemQuantity = quantity,
                itemValue = value,
                cartValue = cartManager.GetCartValue(HttpContext.Session)

            };


            return Json(model);
        }

    }
}
