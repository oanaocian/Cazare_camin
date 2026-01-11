using System.ComponentModel.DataAnnotations;

namespace Cazare_camin.Shared.Models
{
    public class Camera
    {
        public int CameraId { get; set; }

        [Required(ErrorMessage = "CaminId este obligatoriu")]
        public int CaminId { get; set; }

        [Required(ErrorMessage = "Numărul camerei este obligatoriu")]
        [StringLength(10)]
        public string NumarCamera { get; set; } = string.Empty;

        [Range(0, 30, ErrorMessage = "Etajul trebuie să fie între 0 și 30")]
        public int Etaj { get; set; }

        [Range(1, 8, ErrorMessage = "Capacitatea trebuie să fie între 1 și 8")]
        public int Capacitate { get; set; }

        // Navigation property name for display
        public string? NumeCamin { get; set; }
    }
}
