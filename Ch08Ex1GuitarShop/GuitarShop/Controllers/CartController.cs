using GuitarShop.Models;
using Microsoft.AspNetCore.Mvc;

namespace GuitarShop.Controllers
{
    public class CartController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Add(string id)
        {
            TempData.Add("message", id.Replace('-', ' ') + " added to cart.");
            return RedirectToAction("Index", "Product");
        }
    }
}
