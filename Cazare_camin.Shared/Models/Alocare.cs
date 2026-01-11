using System.ComponentModel.DataAnnotations;

namespace Cazare_camin.Shared.Models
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

        // Navigation property names for display
        public string? NumeStudent { get; set; }
        public string? NumarCamera { get; set; }
    }
}
