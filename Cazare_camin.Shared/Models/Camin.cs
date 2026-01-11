using System.ComponentModel.DataAnnotations;

namespace Cazare_camin.Shared.Models
{
    public class Camin
    {
        public int CaminId { get; set; }

        [Required(ErrorMessage = "Numele căminului este obligatoriu")]
        [StringLength(80)]
        public string NumeCamin { get; set; } = string.Empty;

        [Required(ErrorMessage = "Adresa este obligatorie")]
        [StringLength(120)]
        public string Adresa { get; set; } = string.Empty;

        public int LocuriTotale { get; set; } = 0;
    }
}
