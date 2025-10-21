namespace mvp.Data.Entities.Abstractions.Interface;

public interface IEntity
{
    IReadOnlyList<IDomainEvent> GetDomainEvents();
    void ClearDomainEvents();
}