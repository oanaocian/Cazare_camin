using Cazare_camin.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Cazare_camin.Models
{
    public class Camera
    {
        public int CameraId { get; set; }

        [Required]
        public int CaminId { get; set; }

        [Required, StringLength(10)]
        public string NumarCamera { get; set; } = string.Empty;

        [Range(0, 30)]
        public int Etaj { get; set; }

        [Range(1, 8, ErrorMessage = "Capacitatea trebuie să fie între 1 și 8.")]
        public int Capacitate { get; set; }
        
        public Camin? Camin { get; set; }
        public ICollection<Alocare> Alocari { get; set; } = new List<Alocare>();
    }
}
