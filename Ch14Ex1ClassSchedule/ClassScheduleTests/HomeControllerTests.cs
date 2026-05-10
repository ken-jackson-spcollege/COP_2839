using Moq;
using Microsoft.AspNetCore.Mvc;
using ClassSchedule.Models;
using ClassSchedule.Controllers;

namespace ClassScheduleTests
{
    public class HomeControllerTests
    {
        [Fact]
        public void IndexActionMethod_ReturnsAViewResult()
        {
            var repClass = new Mock<IRepository<Class>>();
            var repDay = new Mock<IRepository<Day>>();
            var controller = new HomeController(repClass.Object, repDay.Object);

            var result = controller.Index(0);

            Assert.IsType<ViewResult>(result);
        }
    }
}