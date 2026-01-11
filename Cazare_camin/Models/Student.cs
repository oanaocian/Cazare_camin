using Cazare_camin.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Cazare_camin.Models
{
    public class Student
    {
        public int StudentId { get; set; }

        [Required, StringLength(50)]
        [RegularExpression(@"^[A-Za-zĂÂÎȘȚăâîșț \-]+$", ErrorMessage = "Numele poate conține doar litere, spații și -")]
        public string Nume { get; set; } = string.Empty;

        [Required, StringLength(50)]
        [RegularExpression(@"^[A-Za-zĂÂÎȘȚăâîșț \-]+$", ErrorMessage = "Prenumele poate conține doar litere, spații și -")]
        public string Prenume { get; set; } = string.Empty;

        [Required, EmailAddress, StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required, StringLength(15)]
        [RegularExpression(@"^\+?[0-9]{9,15}$", ErrorMessage = "Telefon invalid (ex: 07xxxxxxxx sau +40...)")]
        public string Telefon { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Facultate { get; set; } = string.Empty;

        [Required]
        [Range(1, 6, ErrorMessage = "Anul de studiu trebuie să fie între 1 și 6")]
        public int AnStudiu { get; set; }

        public ICollection<Aplicare> Aplicari { get; set; } = new List<Aplicare>();
        public ICollection<Alocare> Alocari { get; set; } = new List<Alocare>();
    }
}

