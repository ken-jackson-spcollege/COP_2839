using Microsoft.AspNetCore.Mvc;
using TempManager.Models;

namespace TempManager.Controllers
{
    public class ValidationController : Controller
    {
        private TempManagerContext data;
        public ValidationController(TempManagerContext context)
        {
            data = context;
        }

        public JsonResult CheckDate(string date)
        {
            DateTime dt = DateTime.Parse(date);
            if (!data.Temps.Where(t => t.Date == dt).Any())
            {
                return Json(true);
            }
            return Json(String.Format("An entry for the date '{0}' already exists.", date));

        }
    }
}
