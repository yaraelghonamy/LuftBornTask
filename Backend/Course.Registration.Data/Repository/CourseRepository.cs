using Course.Registration.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Course.Registration.Data.Repository
{
    public class CourseRepository
    {
        private RegistrationDBContext _dbContext;
        public CourseRepository(RegistrationDBContext dBContext)
        {
            _dbContext = dBContext;
        }

        public async Task<List<Courses>> GetCoursesAsync()
        {
            return await _dbContext.Courses.ToListAsync();
        }

        public async Task<Courses> GetCoursesByIDAsync(int ID)
        {
            return await _dbContext.Courses.FirstOrDefaultAsync(x => x.Id == ID);
        }

        public async Task<Courses> AddCourseAsync(Courses course)
        {
            _dbContext.Courses.Add(course);
            await _dbContext.SaveChangesAsync();
            return course;
        }

        public async Task DeleteCourseAsync(int courseID)
        {
            var course = await _dbContext.Courses.FirstOrDefaultAsync(c => c.Id == courseID);
            if (course != null)
            {
                _dbContext.Courses.Remove(course);
                await _dbContext.SaveChangesAsync();
            }
        }

        public async Task<Courses> UpdateCourseAsync(Courses updatedCourse)
        {
            var course = await _dbContext.Courses.FirstOrDefaultAsync(c => c.Id == updatedCourse.Id);
            if (course == null)
                return null;

            course.CourseName = updatedCourse.CourseName;
            course.Description = updatedCourse.Description;
            course.startDate = updatedCourse.startDate;
            course.endDate = updatedCourse.endDate;

            await _dbContext.SaveChangesAsync();
            return course;
        }
    }
}
