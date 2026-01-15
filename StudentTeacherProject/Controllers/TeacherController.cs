using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace StudentTeacherProject.Controllers
{
    [ApiController]
    [Route("api/teachers")]
    public class TeacherController : ControllerBase
    {
        private readonly Data.StudentTeacherDB _context;
        public TeacherController(Data.StudentTeacherDB context)
        {
            _context = context;
        }
        // GET: api/teachers
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var teachers = await _context.Teachers.ToListAsync();
            return Ok(teachers);
        }
        // GET: api/teachers/1
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var teacher = await _context.Teachers.FindAsync(id);
            if (teacher == null) return NotFound();
            return Ok(teacher);
        }
        // POST: api/teachers
        [HttpPost]
        public async Task<IActionResult> Create(Models.Teacher teacher)
        {
            _context.Teachers.Add(teacher);
            await _context.SaveChangesAsync();
            return Ok(teacher);
        }
        // PUT: api/teachers/1
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Models.Teacher teacher)
        {
            if (id != teacher.Id) return BadRequest();
            _context.Entry(teacher).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok(teacher);
        }
        // DELETE: api/teachers/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var teacher = await _context.Teachers.FindAsync(id);
            if (teacher == null) return NotFound();
            _context.Teachers.Remove(teacher);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
