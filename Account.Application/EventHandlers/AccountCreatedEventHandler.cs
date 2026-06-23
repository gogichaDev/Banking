using Account.Domain.Events;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Account.Application.EventHandlers;

public sealed class AccountCreatedEventHandler : INotificationHandler<AccountCreatedEvent>
{
    private readonly ILogger<AccountCreatedEventHandler> _logger;

    public AccountCreatedEventHandler(ILogger<AccountCreatedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(AccountCreatedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Account {AccountId} created for user {UserId} at {OccurredOn}",
            notification.AccountId, notification.UserId, notification.CreatedAt);

        return Task.CompletedTask;
    }
}
