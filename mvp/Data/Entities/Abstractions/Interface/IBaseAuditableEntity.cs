namespace mvp.Data.Entities.Abstractions.Interface;

public interface IBaseAuditableEntity
{
    DateTime? CreatedDateTime { get; set; }
    string? CreatedBy { get; set; }
    DateTime? ModifiedDateTime { get; set; }
    string? ModifiedBy { get; set; }
}