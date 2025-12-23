using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace StudentAPI.Models
{
    public class Course
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Teacher { get; set; }

        // One Course -> Many Students
        public virtual ICollection<Student> Students { get; set; }
    }
}
