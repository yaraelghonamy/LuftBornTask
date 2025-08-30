using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using Course.Registration.Services.Services;
using Course.Registration.Data.Entities;

namespace CourseRegistration.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly CoursesService _service;
        public CoursesController(CoursesService service)
        {
            _service = service;
        }

        [Route("GetCourses")]
        [HttpGet]
        public async Task<IActionResult> GetAllCourses()
        {
            var Courses = await _service.GetCoursesAsync();
            return this.Ok(Courses);
        }

        [Route("GetCourse")]
        [HttpGet]
        public async Task<IActionResult> GetCourseById(int ID)
        {
            var Course = await _service.GetCoursesByIDAsync(ID);
            return this.Ok(Course);
        }

        [Route("AddCourse")]
        [HttpPost]
        public async Task<IActionResult> AddCourse([FromBody] Courses newCourse)
        {
            var Course = await _service.AddCourse(newCourse);
            return this.Ok(Course);
        }

        [Route("UpdateCourse")]
        [HttpPut]
        public async Task<IActionResult> UpdateCourse([FromBody] Courses updatedCourse)
        {
            var Course = await _service.UpdateCourse(updatedCourse);
            return this.Ok(Course);
        }

        [Route("DeleteCourse")]
        [HttpDelete]
        public async Task<IActionResult> DeleteCourse([Required] int courseID)
        {
            await _service.DeleteCourse(courseID);
            return this.Ok();
        }
    }
}
