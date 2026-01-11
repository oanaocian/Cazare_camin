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
    public class IndexModel : PageModel
    {
        private readonly Cazare_camin.Data.CazareCaminContext _context;

        public IndexModel(Cazare_camin.Data.CazareCaminContext context)
        {
            _context = context;
        }

        public IList<Plata> Plata { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Plata = await _context.Plati
                .Include(p => p.Alocare)
                    .ThenInclude(a => a.Student)
                .Include(p => p.Alocare)
                    .ThenInclude(a => a.Camera)
                        .ThenInclude(c => c.Camin)
                .OrderByDescending(p => p.DataPlata)
                .ToListAsync();

        }
    }
}
