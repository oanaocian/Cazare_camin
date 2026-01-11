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
    public class IndexModel : PageModel
    {
        private readonly Cazare_camin.Data.CazareCaminContext _context;

        public IndexModel(Cazare_camin.Data.CazareCaminContext context)
        {
            _context = context;
        }

        public IList<Alocare> Alocare { get;set; } = default!;

        public async Task OnGetAsync()
        {
            Alocare = await _context.Alocari
                .Include(a => a.Aplicare)
                .Include(a => a.Camera)
                .Include(a => a.Student).ToListAsync();
        }
    }
}
