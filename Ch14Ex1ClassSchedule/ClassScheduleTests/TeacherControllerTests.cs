using Moq;
using Microsoft.AspNetCore.Mvc;
using ClassSchedule.Models;
using ClassSchedule.Controllers;

namespace ClassScheduleTests
{
    public class TeacherControllerTests
    {
        [Fact]
        public void IndexActionMethod_ReturnsAViewResult()
        {
            var rep = new Mock<IRepository<Teacher>>();
            var controller = new TeacherController(rep.Object);

            var result = controller.Index();

            Assert.IsType<ViewResult>(result);
        }

        [Fact]
        public void IndexActionMethod_ModelIsAListOfTeacherObjects()
        {
            var rep = new Mock<IRepository<Teacher>>();
            rep.Setup(r => r.List(It.IsAny<QueryOptions<Teacher>>()))
       .Returns(new List<Teacher>());
            var controller = new TeacherController(rep.Object);

            var result = controller.Index();

            Assert.IsType<List<Teacher>>(result.Model);
        }
    }
}
