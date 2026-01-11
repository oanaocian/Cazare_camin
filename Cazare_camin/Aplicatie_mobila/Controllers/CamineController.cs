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
    public class CamineController : ControllerBase
    {
        private readonly CazareCaminContext _context;

        public CamineController(CazareCaminContext context)
        {
            _context = context;
        }

        // GET: api/Camine
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SharedModels.Camin>>> GetCamine()
        {
            var camine = await _context.Camine
                .Select(c => new SharedModels.Camin
                {
                    CaminId = c.CaminId,
                    NumeCamin = c.NumeCamin,
                    Adresa = c.Adresa
                })
                .ToListAsync();

            return Ok(camine);
        }

        // GET: api/Camine/5
        [HttpGet("{id}")]
        public async Task<ActionResult<SharedModels.Camin>> GetCamin(int id)
        {
            var camin = await _context.Camine.FindAsync(id);

            if (camin == null)
            {
                return NotFound();
            }

            return new SharedModels.Camin
            {
                CaminId = camin.CaminId,
                NumeCamin = camin.NumeCamin,
                Adresa = camin.Adresa
            };
        }

        // POST: api/Camine
        [HttpPost]
        public async Task<ActionResult<SharedModels.Camin>> PostCamin(SharedModels.Camin caminDto)
        {
            try
            {
                var camin = new Models.Camin
                {
                    NumeCamin = caminDto.NumeCamin ?? "",
                    Adresa = caminDto.Adresa ?? "",
                    LocuriTotale = caminDto.LocuriTotale,
                    Camere = new List<Models.Camera>(),
                    AplicariPreferinta = new List<Models.Aplicare>()
                };

                _context.Camine.Add(camin);
                await _context.SaveChangesAsync();

                caminDto.CaminId = camin.CaminId;
                return CreatedAtAction(nameof(GetCamin), new { id = camin.CaminId }, caminDto);
            }
            catch (Exception ex)
            {
                var innerMessage = ex.InnerException?.Message ?? "No inner exception";
                return StatusCode(500, $"Error: {ex.Message} | Inner: {innerMessage}");
            }
        }

        // PUT: api/Camine/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCamin(int id, SharedModels.Camin caminDto)
        {
            if (id != caminDto.CaminId)
            {
                return BadRequest();
            }

            var camin = await _context.Camine.FindAsync(id);
            if (camin == null)
            {
                return NotFound();
            }

            camin.NumeCamin = caminDto.NumeCamin;
            camin.Adresa = caminDto.Adresa;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Camine/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCamin(int id)
        {
            var camin = await _context.Camine.FindAsync(id);
            if (camin == null)
            {
                return NotFound();
            }

            _context.Camine.Remove(camin);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
