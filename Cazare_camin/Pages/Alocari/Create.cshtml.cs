using System;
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
            Alocare = new Alocare
            {
                DataAlocare = DateTime.Today
            };
            return Page();
        }

        [BindProperty]
        public Alocare Alocare { get; set; } = default!;

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                PopulateDropDownLists(Alocare?.AplicareId, Alocare?.CameraId);
                return Page();
            }

            var aplicare = await _context.Aplicari
                .Include(a => a.Student)
                .Include(a => a.Alocare)
                .FirstOrDefaultAsync(a => a.AplicareId == Alocare.AplicareId);

            if (aplicare == null)
            {
                ModelState.AddModelError(string.Empty, "Aplicarea selectată nu există.");
                PopulateDropDownLists(Alocare.AplicareId, Alocare.CameraId);
                return Page();
            }

            if (aplicare.Alocare != null)
            {
                ModelState.AddModelError("Alocare.AplicareId", "Această aplicare are deja o alocare.");
                PopulateDropDownLists(Alocare.AplicareId, Alocare.CameraId);
                return Page();
            }

            Alocare.StudentId = aplicare.StudentId;

            if (Alocare.DataAlocare == default)
                Alocare.DataAlocare = DateTime.Today;

            var camera = await _context.Camere
                .FirstOrDefaultAsync(c => c.CameraId == Alocare.CameraId);

            if (camera == null)
            {
                ModelState.AddModelError("Alocare.CameraId", "Camera selectată nu există.");
                PopulateDropDownLists(Alocare.AplicareId, Alocare.CameraId);
                return Page();
            }

            if (Alocare.DataStart.HasValue && Alocare.DataSfarsit.HasValue &&
                Alocare.DataSfarsit.Value.Date < Alocare.DataStart.Value.Date)
            {
                ModelState.AddModelError("Alocare.DataSfarsit", "DataSfarsit trebuie să fie după DataStart.");
                PopulateDropDownLists(Alocare.AplicareId, Alocare.CameraId);
                return Page();
            }

            var startNou = (Alocare.DataStart ?? DateTime.MinValue).Date;
            var endNou = (Alocare.DataSfarsit ?? DateTime.MaxValue).Date;

            var ocupareInInterval = await _context.Alocari
                .Where(a => a.CameraId == Alocare.CameraId)
                .Where(a =>
                    (a.DataStart ?? DateTime.MinValue).Date <= endNou &&
                    (a.DataSfarsit ?? DateTime.MaxValue).Date >= startNou
                )
                .CountAsync();

            if (ocupareInInterval >= camera.Capacitate)
            {
                ModelState.AddModelError("Alocare.CameraId",
                    $"Camera {camera.NumarCamera} este plină în perioada selectată (capacitate {camera.Capacitate}). Alege altă cameră.");
                PopulateDropDownLists(Alocare.AplicareId, Alocare.CameraId);
                return Page();
            }

            aplicare.Status = StatusAplicare.Approved;

            _context.Alocari.Add(Alocare);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }

        private void PopulateDropDownLists(object? selectedAplicare = null, object? selectedCamera = null)
        {
            var aplicariQuery = _context.Aplicari
                .Include(a => a.Student)
                .Include(a => a.Alocare)
                .Where(a => a.Alocare == null)
                .OrderByDescending(a => a.DataAplicare)
                .Select(a => new
                {
                    a.AplicareId,
                    DisplayText = a.Student!.Nume + " " + a.Student!.Prenume
                                 + " | " + a.DataAplicare.ToString("yyyy-MM-dd")
                                 + " | " + a.Status.ToString()
                });

            var camereQuery = _context.Camere
                .Include(c => c.Camin)
                .OrderBy(c => c.Camin!.NumeCamin)
                .ThenBy(c => c.NumarCamera)
                .Select(c => new
                {
                    c.CameraId,
                    DisplayText = c.Camin!.NumeCamin + " | Camera " + c.NumarCamera
                                 + " | Etaj " + c.Etaj
                                 + " | Cap " + c.Capacitate
                });

            ViewData["AplicareId"] = new SelectList(aplicariQuery, "AplicareId", "DisplayText", selectedAplicare);
            ViewData["CameraId"] = new SelectList(camereQuery, "CameraId", "DisplayText", selectedCamera);
        }
    }
}
