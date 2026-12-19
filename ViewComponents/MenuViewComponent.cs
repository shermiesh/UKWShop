using Microsoft.AspNetCore.Mvc;
using UKWShop.DAL;
using UKWShop.Infrastructure;

namespace UKWShop.ViewComponents
{
    public class MenuViewComponent : ViewComponent
    {
        FilmsContext db;
        public MenuViewComponent(FilmsContext db)
        {
            this.db = db;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var categories = db.Categories.ToList();
            CartManager cartManager = new CartManager();

            ViewBag.CartQuantity = cartManager.GetCartQuantity(HttpContext.Session);

            return await Task.FromResult(View("_Menu", categories));
        }
    }
}
