namespace Domain.Entities.Common
{
    public abstract class BaseEntity : IHasUpdatedAt
    {
        protected BaseEntity()
        {
            Id = Guid.CreateVersion7();
            CreatedAt = DateTimeOffset.UtcNow;
        }

        protected BaseEntity(Guid id, DateTimeOffset createdAt, DateTimeOffset? updatedAt)
        {
            if (id == Guid.Empty)
                throw new ArgumentException("Id cannot be empty.");

            if (updatedAt.HasValue && updatedAt.Value < createdAt)
                throw new ArgumentException(
                    "UpdatedAt cannot be earlier than CreatedAt.",
                    nameof(updatedAt));

            Id = id;
            CreatedAt = createdAt;
            UpdatedAt = updatedAt;
        }

        public Guid Id { get; private init; }

        public DateTimeOffset CreatedAt { get; private init; }

        public DateTimeOffset? UpdatedAt { get; set; }
    }
}
