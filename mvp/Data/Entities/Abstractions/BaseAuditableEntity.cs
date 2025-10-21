using mvp.Data.Entities.Abstractions.Interface;

namespace mvp.Data.Entities.Abstractions;

public abstract class BaseAuditableEntity<T> : Entity<T>, IBaseAuditableEntity
{
    protected BaseAuditableEntity(T id) : base(id)
    {
    }

    protected BaseAuditableEntity() { }

    public DateTime? CreatedDateTime { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? ModifiedDateTime { get; set; }
    public string? ModifiedBy { get; set; }
}