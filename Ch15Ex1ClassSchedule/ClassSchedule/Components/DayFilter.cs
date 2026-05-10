using ClassSchedule.Models;
using Microsoft.AspNetCore.Builder.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace ClassSchedule.Components
{
    public class DayFilter : ViewComponent
    {
        private IRepository<Day> days { get; set; }
        public DayFilter(IRepository<Day> rep) => days = rep;

        public IViewComponentResult Invoke()
        {
            var options = new QueryOptions<Day>
            {
                OrderBy = d => d.DayId
            };

            var dayList = days.List(options);

            return View(dayList);
        }
    }
}
