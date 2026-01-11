using Cazare_camin.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Cazare_camin.Models
{
    public class Alocare
    {
        public int AlocareId { get; set; }

        [Required]
        public int AplicareId { get; set; }

        [Required]
        public int StudentId { get; set; }

        [Required]
        public int CameraId { get; set; }

        [DataType(DataType.Date)]
        public DateTime DataAlocare { get; set; } = DateTime.Today;

        [DataType(DataType.Date)]
        public DateTime? DataStart { get; set; }

        [DataType(DataType.Date)]
        public DateTime? DataSfarsit { get; set; }

        [StringLength(300)]
        public string? ObservatiiAdmin { get; set; }

        public Aplicare? Aplicare { get; set; }
        public Student? Student { get; set; }
        public Camera? Camera { get; set; }

        public ICollection<Plata> Plati { get; set; } = new List<Plata>();
    }
}
