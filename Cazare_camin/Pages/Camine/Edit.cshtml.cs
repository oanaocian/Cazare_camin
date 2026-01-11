using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Cazare_camin.Data;
using Cazare_camin.Models;

namespace Cazare_camin.Pages.Camine
{
    public class EditModel : PageModel
    {
        private readonly Cazare_camin.Data.CazareCaminContext _context;

        public EditModel(Cazare_camin.Data.CazareCaminContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Camin Camin { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var camin =  await _context.Camine.FirstOrDefaultAsync(m => m.CaminId == id);
            if (camin == null)
            {
                return NotFound();
            }
            Camin = camin;
            return Page();
        }

        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more information, see https://aka.ms/RazorPagesCRUD.
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            _context.Attach(Camin).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CaminExists(Camin.CaminId))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return RedirectToPage("./Index");
        }

        private bool CaminExists(int id)
        {
            return _context.Camine.Any(e => e.CaminId == id);
        }
    }
}
