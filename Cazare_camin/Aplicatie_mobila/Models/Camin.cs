using Cazare_camin.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Cazare_camin.Models
{
    public class Camin
    {
        public int CaminId { get; set; }

        [Required, StringLength(80)]
        public string NumeCamin { get; set; } = string.Empty;

        [Required, StringLength(120)]
        public string Adresa { get; set; } = string.Empty;

        public int LocuriTotale { get; set; } = 0;

        public ICollection<Camera> Camere { get; set; } = new List<Camera>();
        public ICollection<Aplicare> AplicariPreferinta { get; set; } = new List<Aplicare>(); // optional, dacă vrei reverse nav
    }
}
