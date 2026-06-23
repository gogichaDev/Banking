using Account.Domain.Enums;
using Account.Domain.valueObjects;
using Shared.Kernel.Common;
using Shared.Kernel.Events;

namespace Account.Domain.Events;

public record MoneyDepositedEvent : BaseDomainEvents
{
    public string AccountNumber { get; init; }
    public decimal Amount { get; init; }
    public Guid UserId { get; init; }

    public MoneyDepositedEvent(Guid userId, decimal amount, string accountNumber)
    {
        UserId = userId;
        Amount = amount;
        AccountNumber = accountNumber;
    }
}
