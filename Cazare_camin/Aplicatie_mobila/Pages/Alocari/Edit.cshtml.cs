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

namespace Cazare_camin.Pages.Alocari
{
    public class EditModel : PageModel
    {
        private readonly Cazare_camin.Data.CazareCaminContext _context;

        public EditModel(Cazare_camin.Data.CazareCaminContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Alocare Alocare { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var alocare =  await _context.Alocari.FirstOrDefaultAsync(m => m.AlocareId == id);
            if (alocare == null)
            {
                return NotFound();
            }
            Alocare = alocare;
           ViewData["AplicareId"] = new SelectList(_context.Aplicari, "AplicareId", "AplicareId");
           ViewData["CameraId"] = new SelectList(_context.Camere, "CameraId", "NumarCamera");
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

            _context.Attach(Alocare).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AlocareExists(Alocare.AlocareId))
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

        private bool AlocareExists(int id)
        {
            return _context.Alocari.Any(e => e.AlocareId == id);
        }
    }
}
