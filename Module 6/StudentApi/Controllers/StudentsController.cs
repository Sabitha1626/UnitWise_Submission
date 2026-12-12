
using Microsoft.AspNetCore.Mvc;
using StudentApi.Models;

namespace StudentApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private static readonly List<Student> _students = new()
    {
        new Student { Id = 1, Name = "Shabii", Department = "AIDS" },
        new Student { Id = 2, Name = "Delip", Department = "ECE" }
    };

    private readonly ILogger<StudentsController> _logger;

    public StudentsController(ILogger<StudentsController> logger)
    {
        _logger = logger;
    }

    // GET: api/students
    [HttpGet]
    public ActionResult<IEnumerable<Student>> GetAll()
    {
        _logger.LogInformation("Retrieving all students.");

        return Ok(_students);
    }

    // GET: api/students/1
    [HttpGet("{id:int}")]
    public ActionResult<Student> GetById(int id)
    {
        try
        {
            var student = _students.FirstOrDefault(s => s.Id == id);

            if (student is null)
            {
                _logger.LogWarning(
                    "Student with ID {StudentId} was not found.", id);

                return NotFound();
            }

            _logger.LogInformation(
                "Student with ID {StudentId} was successfully retrieved.", id);

            return Ok(student);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Unexpected error occurred while retrieving student ID {StudentId}.",
                id);

            return StatusCode(500, "An unexpected error occurred.");
        }
    }

    // POST: api/students
    [HttpPost]
    public ActionResult<Student> Create(Student student)
    {
        student.Id = _students.Count == 0
            ? 1
            : _students.Max(s => s.Id) + 1;

        _students.Add(student);

        _logger.LogInformation(
            "New student with ID {StudentId} was created.", student.Id);

        return CreatedAtAction(
            nameof(GetById),
            new { id = student.Id },
            student);
    }

    // DELETE: api/students/1
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var student = _students.FirstOrDefault(s => s.Id == id);

        if (student is null)
        {
            _logger.LogWarning(
                "Cannot delete student. ID {StudentId} was not found.", id);

            return NotFound();
        }

        _students.Remove(student);

        _logger.LogInformation(
            "Student with ID {StudentId} was deleted.", id);

        return Ok();
    }
}
