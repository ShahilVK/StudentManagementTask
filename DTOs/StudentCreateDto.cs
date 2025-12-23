using System;
using System.ComponentModel.DataAnnotations;

namespace StudentAPI.DTOs
{
    public class StudentCreateDto
    {
        [Required]
        public string Name { get; set; }

        [Range(1, 100)]
        public int Age { get; set; }

        public DateTime Dob { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        [Phone]
        public string Phone { get; set; }

        [Required]
        public string Password { get; set; }

        [Required]
        public int CourseId { get; set; }
    }
}
