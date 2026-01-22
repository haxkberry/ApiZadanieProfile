namespace ApiZadanieProfile.DTOs
{
    public class UserProfileDto
    {
        public int Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string HomeName { get; set; } = "dom";
        public string? Address { get; set; }
        public string SubscriptionType { get; set; } = "Free";
        public List<TagDto> Tags { get; set; } = new List<TagDto>();
    }

    public class CreateUserProfileDto
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string HomeName { get; set; } = "dom";
        public string? Address { get; set; }
        public string SubscriptionType { get; set; } = "Free";
    }

    public class UpdateUserProfileDto
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? HomeName { get; set; }
        public string? Address { get; set; }
        public string? SubscriptionType { get; set; }
    }
}
