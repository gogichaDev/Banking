using Shared.Kernel.Events;

namespace Account.Domain.Events;

public record MoneyWithdrawnEvent : BaseDomainEvents
{
    public string AccountNumber { get; init; }
    public decimal Amount { get; init; }
    public Guid UserId { get; init; }

    public MoneyWithdrawnEvent(Guid userId, decimal amount, string accountNumber)
    {
        UserId = userId;
        Amount = amount;
        AccountNumber = accountNumber;
    }
}
