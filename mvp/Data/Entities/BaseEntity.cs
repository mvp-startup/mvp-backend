using System.ComponentModel.DataAnnotations;
using mvp.Data.Entities.Abstractions;

namespace mvp.Data.Entities;

public abstract class BaseEntity : BaseAuditableEntity<int>
{
    protected BaseEntity(int id) : base(id) { }
    protected BaseEntity() { }

    public bool IsDeleted { get; set; } = false;
}

public class User : BaseEntity
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
}