using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Cazare_camin.Data;
using Cazare_camin.Models;

namespace Cazare_camin.Pages.Camere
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
            PopulateCamineDropDownList();
            return Page();
        }

        [BindProperty]
        public Camera Camera { get; set; } = default!;

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                PopulateCamineDropDownList(Camera?.CaminId);
                return Page();
            }

            _context.Camere.Add(Camera);
            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }

        private void PopulateCamineDropDownList(object? selectedCamin = null)
        {
            var camineQuery = _context.Camine
                .OrderBy(c => c.NumeCamin)
                .Select(c => new
                {
                    c.CaminId,
                    DisplayText = c.NumeCamin
                });

            ViewData["CaminId"] = new SelectList(camineQuery, "CaminId", "DisplayText", selectedCamin);
        }
    }
}
