using Cazare_camin.Models;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cazare_camin.Models
{
    public enum MetodaPlata
    {
        Cash = 0,
        Card = 1,
        Transfer = 2
    }

    public class Plata
    {
        public int PlataId { get; set; }

        [Required]
        public int AlocareId { get; set; }

        [DataType(DataType.Date)]
        public DateTime DataPlata { get; set; } = DateTime.Today;

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        [Range(0.01, 100000, ErrorMessage = "Suma trebuie să fie > 0.")]
        public decimal Suma { get; set; }

        [Required]
        public MetodaPlata Metoda { get; set; } = MetodaPlata.Cash;

        [StringLength(7)]
        [RegularExpression(@"^\d{4}-\d{2}$", ErrorMessage = "Format Luna invalid. Folosește YYYY-MM (ex: 2026-01).")]
        public string? Luna { get; set; }

        public Alocare? Alocare { get; set; }
    }
}
