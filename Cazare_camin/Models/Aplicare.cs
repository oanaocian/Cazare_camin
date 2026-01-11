using Cazare_camin.Models;
using System;
using System.ComponentModel.DataAnnotations;

namespace Cazare_camin.Models
{
    public enum StatusAplicare
    {
        Pending = 0,
        Approved = 1,
        Rejected = 2
    }

    public class Aplicare
    {
        public int AplicareId { get; set; }

        [Required]
        public int StudentId { get; set; }

        [DataType(DataType.Date)]
        public DateTime DataAplicare { get; set; } = DateTime.Today;

        [Required(ErrorMessage = "Selectează un cămin preferat.")]
        public int PreferintaCaminId { get; set; }

        [StringLength(300)]
        public string? Observatii { get; set; }

        [Required]
        public StatusAplicare Status { get; set; } = StatusAplicare.Pending;

        public Student? Student { get; set; }
        public Camin? PreferintaCamin { get; set; }

        public Alocare? Alocare { get; set; }
    }
}
