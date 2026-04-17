using Microsoft.EntityFrameworkCore;
using ColegioAPI.Data;
using ColegioAPI.Models;
using ColegioAPI.DTOs;

namespace ColegioAPI.Services
{
    public class CourseService : ICourseService
    {
        private readonly AppDbContext _context;

        public CourseService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CourseResponseDto>> GetAllCoursesAsync()
        {
            return await _context.Courses
                .Select(c => new CourseResponseDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    Credit = c.Credit,
                    Description = c.Description
                })
                .ToListAsync();
        }

        public async Task<CourseResponseDto?> GetCourseByIdAsync(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null) return null;

            return new CourseResponseDto
            {
                Id = course.Id,
                Name = course.Name,
                Credit = course.Credit,
                Description = course.Description
            };
        }

        public async Task<CourseResponseDto> CreateCourseAsync(CourseCreateDto courseDto)
        {
            var course = new Course
            {
                Name = courseDto.Name,
                Credit = courseDto.Credit,
                Description = courseDto.Description
            };

            _context.Courses.Add(course);
            await _context.SaveChangesAsync();

            return new CourseResponseDto
            {
                Id = course.Id,
                Name = course.Name,
                Credit = course.Credit,
                Description = course.Description
            };
        }

        public async Task<bool> UpdateCourseAsync(int id, CourseUpdateDto courseDto)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null) return false;

            course.Name = courseDto.Name;
            course.Credit = courseDto.Credit;
            course.Description = courseDto.Description;

            _context.Entry(course).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}