using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentTeacherProject.Data;
using StudentTeacherProject.Models;

namespace StudentTeacherProject.Controllers
{
    [ApiController]
    [Route("api/students")]
    public class StudentController : ControllerBase
    {
        private readonly StudentTeacherDB _context;

        public StudentController(StudentTeacherDB context)
        {
            _context = context;
        }

        // GET: api/students
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            List<Student> d = await _context.Students.ToListAsync();
            return Ok(d);
        }

        // GET: api/students/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null) return NotFound("Student not Found!");
            return Ok(student);
        }

        // POST: api/students
        [HttpPost]
        public async Task<IActionResult> Create(Student student)
        {
            _context.Students.Add(student);
            await _context.SaveChangesAsync();
            return Ok(student);
        }

        // PUT: api/students/1
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Student student)
        {
            var existingStudent = await _context.Students.FindAsync(id);
            if (existingStudent == null) return NotFound("Student not exist!");

            // Update only non-null/non-default properties
            if (!string.IsNullOrEmpty(student.Name))
                existingStudent.Name = student.Name;

            if (!string.IsNullOrEmpty(student.Department))
                existingStudent.Department = student.Department;

            if (student.Fee > 0)
                existingStudent.Fee = student.Fee;

            await _context.SaveChangesAsync();

            return Ok(existingStudent);
        }

        // DELETE: api/students/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null) return NotFound();

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
