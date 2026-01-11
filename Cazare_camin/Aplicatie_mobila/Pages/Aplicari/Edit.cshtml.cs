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

namespace Cazare_camin.Pages.Aplicari
{
    public class EditModel : PageModel
    {
        private readonly Cazare_camin.Data.CazareCaminContext _context;

        public EditModel(Cazare_camin.Data.CazareCaminContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Aplicare Aplicare { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var aplicare =  await _context.Aplicari.FirstOrDefaultAsync(m => m.AplicareId == id);
            if (aplicare == null)
            {
                return NotFound();
            }
            Aplicare = aplicare;
           ViewData["PreferintaCaminId"] = new SelectList(_context.Camine, "CaminId", "NumeCamin");
           ViewData["StudentId"] = new SelectList(_context.Students, "StudentId", "Email");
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

            _context.Attach(Aplicare).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AplicareExists(Aplicare.AplicareId))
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

        private bool AplicareExists(int id)
        {
            return _context.Aplicari.Any(e => e.AplicareId == id);
        }
    }
}
