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
    public class AlocariController : ControllerBase
    {
        private readonly CazareCaminContext _context;

        public AlocariController(CazareCaminContext context)
        {
            _context = context;
        }

        // GET: api/Alocari
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SharedModels.Alocare>>> GetAlocari()
        {
            var alocari = await _context.Alocari
                .Include(a => a.Student)
                .Include(a => a.Camera)
                .Select(a => new SharedModels.Alocare
                {
                    AlocareId = a.AlocareId,
                    AplicareId = a.AplicareId,
                    StudentId = a.StudentId,
                    CameraId = a.CameraId,
                    DataAlocare = a.DataAlocare,
                    DataStart = a.DataStart,
                    DataSfarsit = a.DataSfarsit,
                    ObservatiiAdmin = a.ObservatiiAdmin,
                    NumeStudent = a.Student != null ? a.Student.Nume + " " + a.Student.Prenume : null,
                    NumarCamera = a.Camera != null ? a.Camera.NumarCamera : null
                })
                .ToListAsync();

            return Ok(alocari);
        }

        // GET: api/Alocari/5
        [HttpGet("{id}")]
        public async Task<ActionResult<SharedModels.Alocare>> GetAlocare(int id)
        {
            var alocare = await _context.Alocari
                .Include(a => a.Student)
                .Include(a => a.Camera)
                .FirstOrDefaultAsync(a => a.AlocareId == id);

            if (alocare == null)
            {
                return NotFound();
            }

            return new SharedModels.Alocare
            {
                AlocareId = alocare.AlocareId,
                AplicareId = alocare.AplicareId,
                StudentId = alocare.StudentId,
                CameraId = alocare.CameraId,
                DataAlocare = alocare.DataAlocare,
                DataStart = alocare.DataStart,
                DataSfarsit = alocare.DataSfarsit,
                ObservatiiAdmin = alocare.ObservatiiAdmin,
                NumeStudent = alocare.Student != null ? alocare.Student.Nume + " " + alocare.Student.Prenume : null,
                NumarCamera = alocare.Camera?.NumarCamera
            };
        }

        // POST: api/Alocari
        [HttpPost]
        public async Task<ActionResult<SharedModels.Alocare>> PostAlocare(SharedModels.Alocare alocareDto)
        {
            var alocare = new Models.Alocare
            {
                AplicareId = alocareDto.AplicareId,
                StudentId = alocareDto.StudentId,
                CameraId = alocareDto.CameraId,
                DataAlocare = alocareDto.DataAlocare,
                DataStart = alocareDto.DataStart,
                DataSfarsit = alocareDto.DataSfarsit,
                ObservatiiAdmin = alocareDto.ObservatiiAdmin
            };

            _context.Alocari.Add(alocare);
            await _context.SaveChangesAsync();

            alocareDto.AlocareId = alocare.AlocareId;
            return CreatedAtAction(nameof(GetAlocare), new { id = alocare.AlocareId }, alocareDto);
        }

        // PUT: api/Alocari/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutAlocare(int id, SharedModels.Alocare alocareDto)
        {
            if (id != alocareDto.AlocareId)
            {
                return BadRequest();
            }

            var alocare = await _context.Alocari.FindAsync(id);
            if (alocare == null)
            {
                return NotFound();
            }

            alocare.AplicareId = alocareDto.AplicareId;
            alocare.StudentId = alocareDto.StudentId;
            alocare.CameraId = alocareDto.CameraId;
            alocare.DataAlocare = alocareDto.DataAlocare;
            alocare.DataStart = alocareDto.DataStart;
            alocare.DataSfarsit = alocareDto.DataSfarsit;
            alocare.ObservatiiAdmin = alocareDto.ObservatiiAdmin;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Alocari/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAlocare(int id)
        {
            var alocare = await _context.Alocari.FindAsync(id);
            if (alocare == null)
            {
                return NotFound();
            }

            _context.Alocari.Remove(alocare);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
