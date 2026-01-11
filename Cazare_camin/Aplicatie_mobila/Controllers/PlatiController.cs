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
    public class PlatiController : ControllerBase
    {
        private readonly CazareCaminContext _context;

        public PlatiController(CazareCaminContext context)
        {
            _context = context;
        }

        // GET: api/Plati
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SharedModels.Plata>>> GetPlati()
        {
            var plati = await _context.Plati
                .Include(p => p.Alocare)
                    .ThenInclude(a => a!.Student)
                .Select(p => new SharedModels.Plata
                {
                    PlataId = p.PlataId,
                    AlocareId = p.AlocareId,
                    DataPlata = p.DataPlata,
                    Suma = p.Suma,
                    Metoda = (SharedModels.MetodaPlata)p.Metoda,
                    Luna = p.Luna,
                    NumeStudent = p.Alocare != null && p.Alocare.Student != null 
                        ? p.Alocare.Student.Nume + " " + p.Alocare.Student.Prenume 
                        : null
                })
                .ToListAsync();

            return Ok(plati);
        }

        // GET: api/Plati/5
        [HttpGet("{id}")]
        public async Task<ActionResult<SharedModels.Plata>> GetPlata(int id)
        {
            var plata = await _context.Plati
                .Include(p => p.Alocare)
                    .ThenInclude(a => a!.Student)
                .FirstOrDefaultAsync(p => p.PlataId == id);

            if (plata == null)
            {
                return NotFound();
            }

            return new SharedModels.Plata
            {
                PlataId = plata.PlataId,
                AlocareId = plata.AlocareId,
                DataPlata = plata.DataPlata,
                Suma = plata.Suma,
                Metoda = (SharedModels.MetodaPlata)plata.Metoda,
                Luna = plata.Luna,
                NumeStudent = plata.Alocare?.Student != null 
                    ? plata.Alocare.Student.Nume + " " + plata.Alocare.Student.Prenume 
                    : null
            };
        }

        // POST: api/Plati
        [HttpPost]
        public async Task<ActionResult<SharedModels.Plata>> PostPlata(SharedModels.Plata plataDto)
        {
            var plata = new Models.Plata
            {
                AlocareId = plataDto.AlocareId,
                DataPlata = plataDto.DataPlata,
                Suma = plataDto.Suma,
                Metoda = (Models.MetodaPlata)plataDto.Metoda,
                Luna = plataDto.Luna
            };

            _context.Plati.Add(plata);
            await _context.SaveChangesAsync();

            plataDto.PlataId = plata.PlataId;
            return CreatedAtAction(nameof(GetPlata), new { id = plata.PlataId }, plataDto);
        }

        // PUT: api/Plati/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPlata(int id, SharedModels.Plata plataDto)
        {
            if (id != plataDto.PlataId)
            {
                return BadRequest();
            }

            var plata = await _context.Plati.FindAsync(id);
            if (plata == null)
            {
                return NotFound();
            }

            plata.AlocareId = plataDto.AlocareId;
            plata.DataPlata = plataDto.DataPlata;
            plata.Suma = plataDto.Suma;
            plata.Metoda = (Models.MetodaPlata)plataDto.Metoda;
            plata.Luna = plataDto.Luna;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Plati/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePlata(int id)
        {
            var plata = await _context.Plati.FindAsync(id);
            if (plata == null)
            {
                return NotFound();
            }

            _context.Plati.Remove(plata);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
