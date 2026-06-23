using Account.Domain.Events;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Account.Application.EventHandlers;

public sealed class MoneyDepositedEventHandler : INotificationHandler<MoneyDepositedEvent>
{
    private readonly ILogger<MoneyDepositedEventHandler> _logger;

    public MoneyDepositedEventHandler(ILogger<MoneyDepositedEventHandler> logger)
    {
        _logger = logger;
    }

    public Task Handle(MoneyDepositedEvent notification, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Deposited {Amount} to account {AccountNumber} (user {UserId})",
            notification.Amount, notification.AccountNumber, notification.UserId);

        return Task.CompletedTask;
    }
}
