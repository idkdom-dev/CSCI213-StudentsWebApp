using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace StudentsWebApp.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string LastName { get; set; } = string.Empty;

        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();

        // EnrollmentDate exists in the database and is non-nullable; provide a default so inserts succeed
        public DateTime EnrollmentDate { get; set; } = DateTime.UtcNow;

        // Email column exists in the database and is non-nullable; ensure model provides a default
        public string Email { get; set; } = string.Empty;
    }
}
