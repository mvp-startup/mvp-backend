namespace mvp.Data.Entities.Abstractions.Interface;

public interface IDomainEvent
{
    DateTime OccurredOn { get; }
}