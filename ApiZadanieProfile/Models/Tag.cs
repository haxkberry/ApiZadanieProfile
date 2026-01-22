using System.ComponentModel.DataAnnotations;

namespace ApiZadanieProfile.Models
{
    public class Tag
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(10)]
        public string Color { get; set; } = string.Empty;

        public int UserProfileId { get; set; }
        public UserProfile? UserProfile { get; set; }
    }
}
