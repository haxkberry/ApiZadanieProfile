using System.ComponentModel.DataAnnotations;

namespace ApiZadanieProfile.Models
{
    public class TagAssignment
    {
        public int Id { get; set; }

        [Required]
        public int TagId { get; set; }
        public Tag? Tag { get; set; }

        [Required]
        [MaxLength(50)]
        public string EntityType { get; set; } = string.Empty;

        [Required]
        public int EntityId { get; set; }

        [Required]
        public int UserId { get; set; }
        public UserProfile? User { get; set; }
    }
}