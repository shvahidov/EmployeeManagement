namespace Domain.Entities
{
    public class Position
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public ICollection<User> Users { get; set; } = [];
    }
}
