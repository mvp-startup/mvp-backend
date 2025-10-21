using mvp.Data.Entities.Abstractions.Interface;

namespace mvp.Utilities.DomainEvents;

public interface IDomainEventDispatcher
{
    Task PublishAsync<TDomainEvent>(TDomainEvent domainEvent, CancellationToken cancellationToken = default) 
        where TDomainEvent : IDomainEvent;
    
    Task PublishAsync(IEnumerable<IDomainEvent> domainEvents, CancellationToken cancellationToken = default);
}