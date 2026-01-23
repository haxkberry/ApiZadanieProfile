using System.ComponentModel.DataAnnotations;

namespace ApiZadanieProfile.Models
{
    public class Przedmiot
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Nazwa { get; set; } = string.Empty;

        [MaxLength(500)]
        public string? Opis { get; set; }

        [Required]
        public int UserId { get; set; }
        public UserProfile? User { get; set; }
    }
}
