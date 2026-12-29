using Microsoft.AspNetCore.Mvc;

namespace ASPNet_Get_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetStudents()
        {
            var students = new List<object>
            {
                new { Id = 1, Name = "Haider" },
                new { Id = 2, Name = "Ali" },
                new { Id = 3, Name = "Ahmed" }
            };

            return Ok(students);
        }
    }
}
