using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentsWebApp.Models
{
    public class Enrollment
    {
        public int Id { get; set; }

        // Make foreign keys nullable to allow existing nulls and optional enrollments
        public int? StudentId { get; set; }

        [ForeignKey("StudentId")]
        public Student? Student { get; set; }

        public int? CourseId { get; set; }

        [ForeignKey("CourseId")]
        public Course? Course { get; set; }

        public string? Grade { get; set; }
    }
}
