using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Cazare_camin.Data;
using Cazare_camin.Models;

namespace Cazare_camin.Pages.Aplicari
{
    public class DeleteModel : PageModel
    {
        private readonly CazareCaminContext _context;

        public DeleteModel(CazareCaminContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Aplicare Aplicare { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            var aplicare = await _context.Aplicari
                .Include(a => a.Student)
                .Include(a => a.PreferintaCamin)
                .FirstOrDefaultAsync(m => m.AplicareId == id);

            if (aplicare == null)
                return NotFound();

            Aplicare = aplicare;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
                return NotFound();

            var aplicare = await _context.Aplicari.FindAsync(id);

            if (aplicare != null)
            {
                _context.Aplicari.Remove(aplicare);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
