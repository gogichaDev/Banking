using Account.Domain.Events;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Account.Application.EventHandlers;

public sealed class MoneyWithdrawnEventHandler : INotificationHandler<MoneyWithdrawnEvent>
{
    private readonly ILogger<MoneyWithdrawnEventHandler> _logger;

    public MoneyWithdrawnEventHandler(ILogger<MoneyWithdrawnEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(MoneyWithdrawnEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Withdrew {Amount} from account {AccountNumber} (user {UserId})",
            notification.Amount, notification.AccountNumber, notification.UserId);

        return Task.CompletedTask;
    }
}
