using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Cazare_camin.Data;
using Cazare_camin.Models;

namespace Cazare_camin.Pages.Camine
{
    public class DetailsModel : PageModel
    {
        private readonly Cazare_camin.Data.CazareCaminContext _context;

        public DetailsModel(Cazare_camin.Data.CazareCaminContext context)
        {
            _context = context;
        }

        public Camin Camin { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var camin = await _context.Camine.FirstOrDefaultAsync(m => m.CaminId == id);
            if (camin == null)
            {
                return NotFound();
            }
            else
            {
                Camin = camin;
            }
            return Page();
        }
    }
}
