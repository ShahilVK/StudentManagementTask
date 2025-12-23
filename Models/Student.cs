using System;
using System.ComponentModel.DataAnnotations;

namespace StudentAPI.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required, MaxLength(50)]
        public string Name { get; set; }

        [Range(1, 100)]
        public int Age { get; set; }

        public DateTime Dob { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        [Phone]
        public string Phone { get; set; }

        [Required, MinLength(6)]
        public string Password { get; set; }

        // Foreign Key
        public int CourseId { get; set; }

        public virtual Course Course { get; set; }
    }
}
