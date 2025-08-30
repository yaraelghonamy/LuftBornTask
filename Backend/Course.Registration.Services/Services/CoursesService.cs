using Course.Registration.Data.Entities;
using Course.Registration.Data.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Course.Registration.Services.Services
{
    public class CoursesService
    {
        private readonly CourseRepository _courseRepo;
        public CoursesService(CourseRepository courseRepository)
        {
            _courseRepo = courseRepository;
        }

        public async Task<Courses> AddCourse(Courses course)
        {
            return await _courseRepo.AddCourseAsync(course);
        }

        public async Task<List<Courses>> GetCoursesAsync()
        {
            return await _courseRepo.GetCoursesAsync();
        }

        public async Task<Courses> GetCoursesByIDAsync(int ID)
        {
            return await _courseRepo.GetCoursesByIDAsync(ID);
        }

        public async Task<Courses> UpdateCourse(Courses course)
        {
            return await _courseRepo.UpdateCourseAsync(course);
        }

        public async Task DeleteCourse(int courseID)
        {
            await _courseRepo.DeleteCourseAsync(courseID);
        }
    }
}
