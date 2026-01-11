using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Cazare_camin.Data;
using Cazare_camin.Models;

namespace Cazare_camin.Pages.Alocari
{
    public class DetailsModel : PageModel
    {
        private readonly Cazare_camin.Data.CazareCaminContext _context;

        public DetailsModel(Cazare_camin.Data.CazareCaminContext context)
        {
            _context = context;
        }

        public Alocare Alocare { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
                return NotFound();

            var alocare = await _context.Alocari
                .Include(a => a.Student)
                .Include(a => a.Aplicare)
                .Include(a => a.Camera)
                    .ThenInclude(c => c.Camin)
                .FirstOrDefaultAsync(m => m.AlocareId == id);

            if (alocare == null)
                return NotFound();

            Alocare = alocare;
            return Page();
        }
    }
}
