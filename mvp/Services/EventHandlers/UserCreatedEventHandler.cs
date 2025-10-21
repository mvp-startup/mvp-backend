using mvp.Data.Entities.Events;
using mvp.Utilities.DomainEvents;

namespace mvp.Services.EventHandlers;

public class UserCreatedEventHandler : IDomainEventHandler<UserCreatedEvent>
{
    private readonly ILogger<UserCreatedEventHandler> _logger;

    public UserCreatedEventHandler(ILogger<UserCreatedEventHandler> logger)
    {
        _logger = logger;
    }

    public async Task HandleAsync(UserCreatedEvent domainEvent, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "User created event handled. UserId: {UserId}, Email: {Email}, OccurredOn: {OccurredOn}",
            domainEvent.UserId,
            domainEvent.Email,
            domainEvent.OccurredOn);

        await Task.CompletedTask;
    }
}