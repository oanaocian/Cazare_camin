using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using Cazare_camin.Data;
using Cazare_camin.Models;

namespace Cazare_camin.Pages.Aplicari
{
    public class IndexModel : PageModel
    {
        private readonly Cazare_camin.Data.CazareCaminContext _context;

        public IndexModel(Cazare_camin.Data.CazareCaminContext context)
        {
            _context = context;
        }

        public IList<Aplicare> Aplicare { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Aplicare = await _context.Aplicari
                .Include(a => a.Student)
                .Include(a => a.PreferintaCamin)
                .OrderByDescending(a => a.DataAplicare)
                .ToListAsync();
        }

    }
}
