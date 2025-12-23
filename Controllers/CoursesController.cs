using Microsoft.AspNetCore.Mvc;
using StudentAPI.Data;
using StudentAPI.Models;

[ApiController]
[Route("api/courses")]
public class CoursesController : ControllerBase
{
    private readonly AppDbContext _context;

    public CoursesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpPost]
    public IActionResult Create(Course course)
    {
        _context.Courses.Add(course);
        _context.SaveChanges();
        return Ok(course);
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(_context.Courses.ToList());
    }
}
