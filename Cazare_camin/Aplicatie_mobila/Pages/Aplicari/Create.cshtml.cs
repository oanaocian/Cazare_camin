using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Cazare_camin.Data;
using Cazare_camin.Models;

namespace Cazare_camin.Pages.Aplicari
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
            PopulateDropDownLists();

            Aplicare = new Aplicare
            {
                DataAplicare = DateTime.Today,
                Status = StatusAplicare.Pending
            };
            return Page();
        }

        [BindProperty]
        public Aplicare Aplicare { get; set; } = default!;

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                PopulateDropDownLists(Aplicare?.StudentId, Aplicare?.PreferintaCaminId);
                return Page();
            }

            if (Aplicare.DataAplicare == default)
                Aplicare.DataAplicare = DateTime.Today;

            Aplicare.Status = StatusAplicare.Pending;

            _context.Aplicari.Add(Aplicare);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }

        private void PopulateDropDownLists(object? selectedStudent = null, object? selectedCamin = null)
        {
            var studentsQuery = _context.Students
                .OrderBy(s => s.Nume)
                .ThenBy(s => s.Prenume)
                .Select(s => new
                {
                    s.StudentId,
                    DisplayText = s.Nume + " " + s.Prenume + " (" + s.Email + ")"
                });

            var camineQuery = _context.Camine
                .OrderBy(c => c.NumeCamin)
                .Select(c => new
                {
                    c.CaminId,
                    DisplayText = c.NumeCamin
                });

            ViewData["StudentId"] = new SelectList(studentsQuery, "StudentId", "DisplayText", selectedStudent);
            ViewData["PreferintaCaminId"] = new SelectList(camineQuery, "CaminId", "DisplayText", selectedCamin);
        }
    }
}