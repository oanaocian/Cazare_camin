using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Cazare_camin.Data;
using Cazare_camin.Models;

namespace Cazare_camin.Pages.Aplicari
{
    public class DetailsModel : PageModel
    {
        private readonly CazareCaminContext _context;

        public DetailsModel(CazareCaminContext context)
        {
            _context = context;
        }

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
    }
}
