using Cazare_camin.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SharedModels = Cazare_camin.Shared.Models;

namespace Cazare_camin.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(AuthenticationSchemes = "Jwt")]
    public class StudentiController : ControllerBase
    {
        private readonly CazareCaminContext _context;

        public StudentiController(CazareCaminContext context)
        {
            _context = context;
        }

        // GET: api/Studenti
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SharedModels.Student>>> GetStudenti()
        {
            var studenti = await _context.Students
                .Select(s => new SharedModels.Student
                {
                    StudentId = s.StudentId,
                    Nume = s.Nume,
                    Prenume = s.Prenume,
                    Email = s.Email,
                    Telefon = s.Telefon,
                    Facultate = s.Facultate,
                    AnStudiu = s.AnStudiu
                })
                .ToListAsync();

            return Ok(studenti);
        }

        // GET: api/Studenti/5
        [HttpGet("{id}")]
        public async Task<ActionResult<SharedModels.Student>> GetStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);

            if (student == null)
            {
                return NotFound();
            }

            return new SharedModels.Student
            {
                StudentId = student.StudentId,
                Nume = student.Nume,
                Prenume = student.Prenume,
                Email = student.Email,
                Telefon = student.Telefon,
                Facultate = student.Facultate,
                AnStudiu = student.AnStudiu
            };
        }

        // POST: api/Studenti
        [HttpPost]
        public async Task<ActionResult<SharedModels.Student>> PostStudent(SharedModels.Student studentDto)
        {
            var student = new Models.Student
            {
                Nume = studentDto.Nume,
                Prenume = studentDto.Prenume,
                Email = studentDto.Email,
                Telefon = studentDto.Telefon,
                Facultate = studentDto.Facultate,
                AnStudiu = studentDto.AnStudiu
            };

            _context.Students.Add(student);
            await _context.SaveChangesAsync();

            studentDto.StudentId = student.StudentId;
            return CreatedAtAction(nameof(GetStudent), new { id = student.StudentId }, studentDto);
        }

        // PUT: api/Studenti/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutStudent(int id, SharedModels.Student studentDto)
        {
            if (id != studentDto.StudentId)
            {
                return BadRequest();
            }

            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                return NotFound();
            }

            student.Nume = studentDto.Nume;
            student.Prenume = studentDto.Prenume;
            student.Email = studentDto.Email;
            student.Telefon = studentDto.Telefon;
            student.Facultate = studentDto.Facultate;
            student.AnStudiu = studentDto.AnStudiu;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Studenti/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
            {
                return NotFound();
            }

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
