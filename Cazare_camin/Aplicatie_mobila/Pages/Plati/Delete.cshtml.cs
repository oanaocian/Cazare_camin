using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Cazare_camin.Data;
using Cazare_camin.Models;

namespace Cazare_camin.Pages.Plati
{
    public class DeleteModel : PageModel
    {
        private readonly Cazare_camin.Data.CazareCaminContext _context;

        public DeleteModel(Cazare_camin.Data.CazareCaminContext context)
        {
            _context = context;
        }

        [BindProperty]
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

        public async Task<IActionResult> OnPostAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var plata = await _context.Plati.FindAsync(id);
            if (plata != null)
            {
                Plata = plata;
                _context.Plati.Remove(Plata);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("./Index");
        }
    }
}
