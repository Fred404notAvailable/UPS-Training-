using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagementAPI.Data;
using StudentManagementAPI.Models.DTO;
using StudentManagementAPI.Models.Entity;

namespace StudentManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly StudentDbContext _dbContext;

        public StudentsController(StudentDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // GET: api/students
        [HttpGet]
        public async Task<IActionResult> GetAllStudents()
        {
            var students = await _dbContext.Students.ToListAsync();
            return Ok(students);
        }

        // GET: api/students/{id}
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetStudentById(Guid id)
        {
            var student = await _dbContext.Students.FindAsync(id);
            if (student is null)
            {
                return NotFound($"Student with ID {id} not found.");
            }
            return Ok(student);
        }

        // POST: api/students
        [HttpPost]
        public async Task<IActionResult> AddStudent(AddStudentDto addStudentDto)
        {
            var student = new Student
            {
                StudentId = Guid.NewGuid(),
                Name = addStudentDto.Name,
                Email = addStudentDto.Email,
                Phone = addStudentDto.Phone,
                Age = addStudentDto.Age,
                Course = addStudentDto.Course,
                Address = addStudentDto.Address
            };

            _dbContext.Students.Add(student);
            await _dbContext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetStudentById), new { id = student.StudentId }, student);
        }

        // PUT: api/students/{id}
        [HttpPut("{id:guid}")]
        public async Task<IActionResult> UpdateStudent(Guid id, UpdateStudentDto updateStudentDto)
        {
            var student = await _dbContext.Students.FindAsync(id);
            if (student is null)
            {
                return NotFound($"Student with ID {id} not found.");
            }

            student.Name = updateStudentDto.Name;
            student.Email = updateStudentDto.Email;
            student.Phone = updateStudentDto.Phone;
            student.Age = updateStudentDto.Age;
            student.Course = updateStudentDto.Course;
            student.Address = updateStudentDto.Address;

            await _dbContext.SaveChangesAsync();
            return Ok(student);
        }

        // DELETE: api/students/{id}
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteStudent(Guid id)
        {
            var student = await _dbContext.Students.FindAsync(id);
            if (student is null)
            {
                return NotFound($"Student with ID {id} not found.");
            }

            _dbContext.Students.Remove(student);
            await _dbContext.SaveChangesAsync();
            return Ok($"Student with ID {id} deleted successfully.");
        }
    }
}
