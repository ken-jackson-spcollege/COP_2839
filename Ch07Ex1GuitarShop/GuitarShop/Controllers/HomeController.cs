using Microsoft.AspNetCore.Mvc;

namespace GuitarShop.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [Route("[action]")]
        public IActionResult About()
        {
            return View();
        }

        [Route("[action]")]
        public ActionResult ContactUs()
        {
            var contact = new Dictionary<string, string>
            {
                {"Phone", "555-123-4567" },
                {"Email", "info@myguitarshop.com" },
                {"Fax", "555-123-4568" }
            };
            return View(contact);
        }
    }
}
