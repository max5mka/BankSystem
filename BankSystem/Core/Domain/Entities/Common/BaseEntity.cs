namespace Domain.Entities.Common
{
    public class BaseEntity
    {
        public Guid Id { get; private init; } = Guid.CreateVersion7();

        public DateTimeOffset CreatedAt { get; private init; } = DateTimeOffset.UtcNow;

        public DateTimeOffset UpdatedAt { get; set; }
    }
}
