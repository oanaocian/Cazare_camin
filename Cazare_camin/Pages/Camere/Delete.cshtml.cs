using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Cazare_camin.Data;
using Cazare_camin.Models;

namespace Cazare_camin.Pages.Camere
{
    public class DeleteModel : PageModel
    {
        private readonly CazareCaminContext _context;

        public DeleteModel(CazareCaminContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Camera Camera { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            var camera = await _context.Camere
                .Include(c => c.Camin)
                .FirstOrDefaultAsync(m => m.CameraId == id);

            if (camera == null)
                return NotFound();

            Camera = camera;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
                return NotFound();

            var camera = await _context.Camere.FindAsync(id);

            if (camera != null)
            {
                _context.Camere.Remove(camera);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
