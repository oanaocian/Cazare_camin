using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Cazare_camin.Data;
using Cazare_camin.Models;

namespace Cazare_camin.Pages.Plati
{
    public class DetailsModel : PageModel
    {
        private readonly CazareCaminContext _context;

        public DetailsModel(CazareCaminContext context)
        {
            _context = context;
        }

        public Plata Plata { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            var plata = await _context.Plati
                .Include(p => p.Alocare)
                    .ThenInclude(a => a.Student)
                .Include(p => p.Alocare)
                    .ThenInclude(a => a.Camera)
                        .ThenInclude(c => c.Camin)
                .FirstOrDefaultAsync(m => m.PlataId == id);

            if (plata == null)
                return NotFound();

            Plata = plata;
            return Page();
        }
    }
}
