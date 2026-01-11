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
    public class CamereController : ControllerBase
    {
        private readonly CazareCaminContext _context;

        public CamereController(CazareCaminContext context)
        {
            _context = context;
        }

        // GET: api/Camere
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SharedModels.Camera>>> GetCamere()
        {
            var camere = await _context.Camere
                .Include(c => c.Camin)
                .Select(c => new SharedModels.Camera
                {
                    CameraId = c.CameraId,
                    CaminId = c.CaminId,
                    NumarCamera = c.NumarCamera,
                    Etaj = c.Etaj,
                    Capacitate = c.Capacitate,
                    NumeCamin = c.Camin != null ? c.Camin.NumeCamin : null
                })
                .ToListAsync();

            return Ok(camere);
        }

        // GET: api/Camere/5
        [HttpGet("{id}")]
        public async Task<ActionResult<SharedModels.Camera>> GetCamera(int id)
        {
            var camera = await _context.Camere
                .Include(c => c.Camin)
                .FirstOrDefaultAsync(c => c.CameraId == id);

            if (camera == null)
            {
                return NotFound();
            }

            return new SharedModels.Camera
            {
                CameraId = camera.CameraId,
                CaminId = camera.CaminId,
                NumarCamera = camera.NumarCamera,
                Etaj = camera.Etaj,
                Capacitate = camera.Capacitate,
                NumeCamin = camera.Camin?.NumeCamin
            };
        }

        // POST: api/Camere
        [HttpPost]
        public async Task<ActionResult<SharedModels.Camera>> PostCamera(SharedModels.Camera cameraDto)
        {
            var camera = new Models.Camera
            {
                CaminId = cameraDto.CaminId,
                NumarCamera = cameraDto.NumarCamera,
                Etaj = cameraDto.Etaj,
                Capacitate = cameraDto.Capacitate
            };

            _context.Camere.Add(camera);
            await _context.SaveChangesAsync();

            cameraDto.CameraId = camera.CameraId;
            return CreatedAtAction(nameof(GetCamera), new { id = camera.CameraId }, cameraDto);
        }

        // PUT: api/Camere/5
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCamera(int id, SharedModels.Camera cameraDto)
        {
            if (id != cameraDto.CameraId)
            {
                return BadRequest();
            }

            var camera = await _context.Camere.FindAsync(id);
            if (camera == null)
            {
                return NotFound();
            }

            camera.CaminId = cameraDto.CaminId;
            camera.NumarCamera = cameraDto.NumarCamera;
            camera.Etaj = cameraDto.Etaj;
            camera.Capacitate = cameraDto.Capacitate;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/Camere/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCamera(int id)
        {
            var camera = await _context.Camere.FindAsync(id);
            if (camera == null)
            {
                return NotFound();
            }

            _context.Camere.Remove(camera);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
