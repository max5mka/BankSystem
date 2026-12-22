namespace Domain.Entities.Common
{
    public interface IHasUpdatedAt
    {
        DateTimeOffset? UpdatedAt { get; set; }
    }
}
