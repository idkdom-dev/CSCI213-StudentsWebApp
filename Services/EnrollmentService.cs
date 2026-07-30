using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StudentsWebApp.Data;
using StudentsWebApp.Models;

namespace StudentsWebApp.Services
{
    public class EnrollmentService
    {
        private readonly StudentsDbContext _db;
        private readonly ILogger<EnrollmentService> _logger;

        public EnrollmentService(StudentsDbContext db, ILogger<EnrollmentService> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<List<Enrollment>> GetAllAsync()
        {
            _logger.LogDebug("GetAllAsync called");
            return await _db.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Course)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Enrollment> GetByIdAsync(int id)
        {
            _logger.LogDebug("GetByIdAsync called for {Id}", id);
            return await _db.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Course)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task AddAsync(Enrollment enrollment)
        {
            _logger.LogInformation("Adding enrollment (student:{StudentId} course:{CourseId})", enrollment.StudentId, enrollment.CourseId);
            _db.Enrollments.Add(enrollment);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(Enrollment enrollment)
        {
            _logger.LogInformation("Updating enrollment {Id}", enrollment.Id);
            _db.Enrollments.Update(enrollment);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            _logger.LogInformation("DeleteAsync called for {Id}", id);
            var e = await _db.Enrollments.FindAsync(id);
            if (e != null)
            {
                _db.Enrollments.Remove(e);
                await _db.SaveChangesAsync();
            }
        }
    }
}
