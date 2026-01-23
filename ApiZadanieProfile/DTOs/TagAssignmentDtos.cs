namespace ApiZadanieProfile.DTOs
{
    public class TagAssignmentDto
    {
        public int Id { get; set; }
        public int TagId { get; set; }
        public string EntityType { get; set; } = string.Empty;
        public int EntityId { get; set; }
        public TagDto? Tag { get; set; }
    }

    public class CreateTagAssignmentDto
    {
        public string EntityType { get; set; } = string.Empty;
        public int EntityId { get; set; }
    }

    public class EntityDto
    {
        public int Id { get; set; }
        public string Nazwa { get; set; } = string.Empty;
        public string? Opis { get; set; }
        public List<TagDto> Tags { get; set; } = new List<TagDto>();
    }
}

