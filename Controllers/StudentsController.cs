using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentAPI.Data;
using StudentAPI.DTOs;
using StudentAPI.Models;
using System.Linq;

namespace StudentAPI.Controllers
{
    [ApiController]
    [Route("api/students")]
    public class StudentsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public StudentsController(AppDbContext context)
        {
            _context = context;
        }

        // CREATE
        [HttpPost]
        public IActionResult Create(StudentCreateDto dto)
        {
            if (!_context.Courses.Any(c => c.Id == dto.CourseId))
                return BadRequest("Invalid CourseId");

            var student = new Student
            {
                Name = dto.Name,
                Age = dto.Age,
                Dob = dto.Dob,
                Email = dto.Email,
                Phone = dto.Phone,
                Password = dto.Password,
                CourseId = dto.CourseId
            };

            _context.Students.Add(student);
            _context.SaveChanges();

            return Ok("Student created successfully");
        }


        // READ + SEARCH + PAGINATION
        [HttpGet]
        public IActionResult GetAll(
            string name = "",
            string course = "",
            int page = 1,
            int pageSize = 5)
        {
            var query = _context.Students
                .Include(s => s.Course)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(s => s.Name.Contains(name));

            if (!string.IsNullOrWhiteSpace(course))
                query = query.Where(s => s.Course.Name.Contains(course));

            var students = query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(s => new StudentDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    Age = s.Age,
                    Dob = s.Dob,
                    Email = s.Email,
                    Phone = s.Phone,
                    CourseName = s.Course.Name
                })
                .ToList();

            return Ok(students);
        }

        // READ BY ID
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var student = _context.Students
                .Include(s => s.Course)
                .Where(s => s.Id == id)
                .Select(s => new StudentDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    Age = s.Age,
                    Dob = s.Dob,
                    Email = s.Email,
                    Phone = s.Phone,
                    CourseName = s.Course.Name
                })
                .FirstOrDefault();

            if (student == null)
                return NotFound();

            return Ok(student);
        }

        // UPDATE
        [HttpPut("{id}")]
        public IActionResult Update(int id, Student updated)
        {
            var student = _context.Students.Find(id);
            if (student == null)
                return NotFound();

            student.Name = updated.Name;
            student.Age = updated.Age;
            student.Dob = updated.Dob;
            student.Email = updated.Email;
            student.Phone = updated.Phone;
            student.CourseId = updated.CourseId;

            _context.SaveChanges();
            return Ok("Student updated successfully");
        }

        // DELETE
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var student = _context.Students.Find(id);
            if (student == null)
                return NotFound();

            _context.Students.Remove(student);
            _context.SaveChanges();
            return Ok("Student deleted successfully");
        }
    }
}
