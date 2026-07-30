using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StudentsWebApp.Models;

namespace StudentsWebApp.Data
{
    public static class SeedData
    {
        public static void Initialize(IServiceProvider serviceProvider)
        {
            using var context = new StudentsDbContext(
                serviceProvider.GetRequiredService<DbContextOptions<StudentsDbContext>>());

            if (context.Students.Any())
            {
                return;   // DB has been seeded
            }

            var students = new Student[]
            {
                new Student { FirstName = "John", LastName = "Doe", Email = "john.doe@example.com", EnrollmentDate = System.DateTime.UtcNow },
                new Student { FirstName = "Jane", LastName = "Smith", Email = "jane.smith@example.com", EnrollmentDate = System.DateTime.UtcNow }
            };

            context.Students.AddRange(students);

            var courses = new Course[]
            {
                new Course { Title = "Calculus", Credits = 4, Description = "Introductory calculus course covering limits, derivatives, and integrals." },
                new Course { Title = "English Literature", Credits = 3, Description = "Survey of English literature from the medieval period to the modern era." }
            };

            context.Courses.AddRange(courses);
            context.SaveChanges();

            context.Enrollments.Add(new Enrollment { StudentId = students[0].Id, CourseId = courses[0].Id, Grade = "A" });
            context.Enrollments.Add(new Enrollment { StudentId = students[1].Id, CourseId = courses[1].Id, Grade = "B" });

            context.SaveChanges();
        }
    }
}
