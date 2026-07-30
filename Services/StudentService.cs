using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using StudentsWebApp.Data;
using StudentsWebApp.Models;

namespace StudentsWebApp.Services
{
    public class StudentService
    {
        private readonly StudentsDbContext _db;
        private readonly ILogger<StudentService> _logger;

        public StudentService(StudentsDbContext db, ILogger<StudentService> logger)
        {
            _db = db;
            _logger = logger;
        }

        public async Task<List<Student>> GetAllAsync()
        {
            _logger.LogDebug("GetAllAsync called");
            return await _db.Students.AsNoTracking().ToListAsync();
        }

        public async Task<Student> GetByIdAsync(int id)
        {
            _logger.LogDebug("GetByIdAsync called for {Id}", id);
            return await _db.Students.FindAsync(id);
        }

        public async Task AddAsync(Student student)
        {
            _logger.LogInformation("Adding student {First} {Last}", student.FirstName, student.LastName);
            _db.Students.Add(student);
            await _db.SaveChangesAsync();
        }

        public async Task UpdateAsync(Student student)
        {
            _logger.LogInformation("Updating student {Id}", student.Id);
            _db.Students.Update(student);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            _logger.LogInformation("DeleteAsync called for {Id}", id);
            var s = await _db.Students.FindAsync(id);
            if (s != null)
            {
                _db.Students.Remove(s);
                await _db.SaveChangesAsync();
            }
        }
    }
}
