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
    public class AplicariController : ControllerBase
    {
        private readonly CazareCaminContext _context;

        public AplicariController(CazareCaminContext context)
        {
            _context = context;
        }

        // GET: api/Aplicari
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SharedModels.Aplicare>>> GetAplicari()
        {
            var aplicari = await _context.Aplicari
                .Include(a => a.Student)
                .Include(a => a.PreferintaCamin)
                .Select(a => new SharedModels.Aplicare
                {
                    AplicareId = a.AplicareId,
                    StudentId = a.StudentId,
                    DataAplicare = a.DataAplicare,
                    PreferintaCaminId = a.PreferintaCaminId,
                    Observatii = a.Observatii,
                    Status = (SharedModels.StatusAplicare)a.Status,
                    NumeStudent = a.Student != null ? a.Student.Nume + " " + a.Student.Prenume : null,
                    NumeCamin = a.PreferintaCamin != null ? a.PreferintaCamin.NumeCamin : null
                })
                .ToListAsync();

            return Ok(aplicari);
        }

        // GET: api/Aplicari/5
        [HttpGet("{id}")]
        public async Task<ActionResult<SharedModels.Aplicare>> GetAplicare(int id)
        {
            var aplicare = await _context.Aplicari
                .Include(a => a.Student)
                .Include(a => a.PreferintaCamin)
                .FirstOrDefaultAsync(a => a.AplicareId == id);

            if (aplicare == null)
            {
                return NotFound();
            }

            return new SharedModels.Aplicare
            {
                AplicareId = aplicare.AplicareId,
                StudentId = aplicare.StudentId,
                DataAplicare = aplicare.DataAplicare,
                PreferintaCaminId = aplicare.PreferintaCaminId,
                Observatii = aplicare.Observatii,
                Status = (SharedModels.StatusAplicare)aplicare.Status,
                NumeStudent = aplicare.Student != null ? aplicare.Student.Nume + " " + aplicare.Student.Prenume : null,
                NumeCamin = aplicare.PreferintaCamin?.NumeCamin
            };
        }

        // POST: api/Aplicari
        [HttpPost]
        public async Task<ActionResult<SharedModels.Aplicare>> PostAplicare(SharedModels.Aplicare aplicareDto)
        {
            var aplicare = new Models.Aplicare
            {
                StudentId = aplicareDto.StudentId,
                DataAplicare = aplicareDto.DataAplicare,
                PreferintaCaminId = aplicareDto.PreferintaCaminId,
                Observatii = aplicareDto.Observatii,
                Status = (Models.StatusAplicare)aplicareDto.Status
            };

            _context.Aplicari.Add(aplicare);
            await _context.SaveChangesAsync();

            aplicareDto.AplicareId = aplicare.AplicareId;
            return CreatedAtAction(nameof(GetAplicare), new { id = aplicare.AplicareId }, aplicareDto);
        }

        // PUT: api/Aplicari/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAplicare(int id, SharedModels.Aplicare aplicareDto)
        {
            if (id != aplicareDto.AplicareId)
            {
                return BadRequest();
            }

            var aplicare = await _context.Aplicari.FindAsync(id);
            if (aplicare == null)
            {
                return NotFound();
            }

            aplicare.StudentId = aplicareDto.StudentId;
            aplicare.DataAplicare = aplicareDto.DataAplicare;
            aplicare.PreferintaCaminId = aplicareDto.PreferintaCaminId;
            aplicare.Observatii = aplicareDto.Observatii;
            aplicare.Status = (Models.StatusAplicare)aplicareDto.Status;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Aplicari/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAplicare(int id)
        {
            var aplicare = await _context.Aplicari.FindAsync(id);
            if (aplicare == null)
            {
                return NotFound();
            }

            _context.Aplicari.Remove(aplicare);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
