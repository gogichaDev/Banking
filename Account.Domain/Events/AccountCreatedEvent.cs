using Account.Domain.Enums;
using Shared.Kernel.Events;

namespace Account.Domain.Events;

public record AccountCreatedEvent : BaseDomainEvents
{
    public Guid AccountId { get; init; }
    
    public Guid UserId { get; init; }

    public AccountCreatedEvent(Guid userId, Guid accountId)
    {
        UserId = userId;
        AccountId = accountId;
    }
}
