namespace MakerLabERP.Api.Common.Domain;

public abstract class BaseEntity : ISoftDeletable
{
    public Guid Id { get; protected set; } = Guid.NewGuid();
    public bool IsDeleted { get; set; } = false;
}