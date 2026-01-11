using System.ComponentModel.DataAnnotations;

namespace Cazare_camin.Shared.Models
{
    public class Student
    {
        public int StudentId { get; set; }

        [Required(ErrorMessage = "Numele este obligatoriu")]
        [StringLength(50)]
        [RegularExpression(@"^[A-Za-zĂÂÎȘȚăâîșț \-]+$", ErrorMessage = "Numele poate conține doar litere, spații și -")]
        public string Nume { get; set; } = string.Empty;

        [Required(ErrorMessage = "Prenumele este obligatoriu")]
        [StringLength(50)]
        [RegularExpression(@"^[A-Za-zĂÂÎȘȚăâîșță \-]+$", ErrorMessage = "Prenumele poate conține doar litere, spații și -")]
        public string Prenume { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email-ul este obligatoriu")]
        [EmailAddress(ErrorMessage = "Email invalid")]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telefonul este obligatoriu")]
        [StringLength(15)]
        [RegularExpression(@"^\+?[0-9]{9,15}$", ErrorMessage = "Telefon invalid (ex: 07xxxxxxxx sau +40...)")]
        public string Telefon { get; set; } = string.Empty;

        [Required(ErrorMessage = "Facultatea este obligatorie")]
        [StringLength(100)]
        public string Facultate { get; set; } = string.Empty;

        [Required(ErrorMessage = "Anul de studiu este obligatoriu")]
        [Range(1, 6, ErrorMessage = "Anul de studiu trebuie să fie între 1 și 6")]
        public int AnStudiu { get; set; }
    }
}
