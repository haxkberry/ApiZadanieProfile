using System.ComponentModel.DataAnnotations;

namespace ApiZadanieProfile.Models
{
    public class UserProfile
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [MaxLength(100)]
        public string HomeName { get; set; } = "dom";

        [MaxLength(200)]
        public string? Address { get; set; }

        [Required]
        public SubscriptionType SubscriptionType { get; set; } = SubscriptionType.Free;

        public List<Tag> Tags { get; set; } = new List<Tag>();
    }
}
