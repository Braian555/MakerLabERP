namespace MakerLabERP.Api.Common.Domain;

public interface ISoftDeletable
{
    bool IsDeleted { get; set; }
}