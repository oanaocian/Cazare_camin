using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Cazare_camin.Data;
using Cazare_camin.Models;

namespace Cazare_camin.Pages.Plati
{
    public class CreateModel : PageModel
    {
        private readonly CazareCaminContext _context;

        public CreateModel(CazareCaminContext context)
        {
            _context = context;
        }

        public IActionResult OnGet()
        {
            PopulateAlocariDropDownList();
            Plata = new Plata
            {
                DataPlata = DateTime.Today
            };
            return Page();
        }

        [BindProperty]
        public Plata Plata { get; set; } = default!;

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                PopulateAlocariDropDownList(Plata?.AlocareId);
                return Page();
            }

            if (Plata.DataPlata == default)
                Plata.DataPlata = DateTime.Today;

            _context.Plati.Add(Plata);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }

        private void PopulateAlocariDropDownList(object? selectedAlocare = null)
        {
            var alocariQuery = _context.Alocari
                .Include(a => a.Student)
                .Include(a => a.Camera)
                    .ThenInclude(c => c.Camin)
                .OrderByDescending(a => a.DataAlocare)
                .Select(a => new
                {
                    a.AlocareId,
                    DisplayText =
                        a.Student!.Nume + " " + a.Student!.Prenume
                        + " | " + a.Camera!.Camin!.NumeCamin
                        + " | Camera " + a.Camera!.NumarCamera
                        + " | " + a.DataAlocare.ToString("yyyy-MM-dd")
                });

            ViewData["AlocareId"] = new SelectList(
                alocariQuery,
                "AlocareId",
                "DisplayText",
                selectedAlocare
            );
        }
    }
}
