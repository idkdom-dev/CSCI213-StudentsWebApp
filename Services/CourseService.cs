using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StudentsWebApp.Data;
using StudentsWebApp.Models;

namespace StudentsWebApp.Services
{
    public class CourseService
    {
        private readonly StudentsDbContext _db;
        private readonly ILogger<CourseService> _logger;

        public CourseService(StudentsDbContext db, ILogger<CourseService> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<List<Course>> GetAllAsync()
        {
            _logger.LogDebug("GetAllAsync called");
            return await _db.Courses.AsNoTracking().ToListAsync();
        }

        public async Task<Course> GetByIdAsync(int id)
        {
            _logger.LogDebug("GetByIdAsync called for {Id}", id);
            return await _db.Courses.FindAsync(id);
        }

        public async Task AddAsync(Course course)
        {
            _logger.LogInformation("Adding course {Title}", course.Title);
            _db.Courses.Add(course);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(Course course)
        {
            _logger.LogInformation("Updating course {Id}", course.Id);
            _db.Courses.Update(course);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            _logger.LogInformation("DeleteAsync called for {Id}", id);
            var c = await _db.Courses.FindAsync(id);
            if (c != null)
            {
                _db.Courses.Remove(c);
                await _db.SaveChangesAsync();
            }
        }
    }
}
