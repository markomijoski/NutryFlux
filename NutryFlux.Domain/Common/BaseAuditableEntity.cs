namespace NutryFlux.Domain.Common;

public abstract class BaseAuditableEntity<TU> : BaseEntity
{
    public string? CreatedById { get; set; }
    public DateTime DateCreated { get; set; } = DateTime.UtcNow;

    public string? LastModifiedById { get; set; }
    public DateTime? DateLastModified { get; set; }
}
