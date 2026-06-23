using Shared.Kernel.Interface;

namespace Shared.Kernel.Events;

public abstract record BaseDomainEvents : IDomainEvent
{
    public Guid Id { get; } = Guid.NewGuid();

    public string EventType { get; }

    public DateTime CreatedAt { get; } = DateTime.UtcNow;

    protected BaseDomainEvents()
    {
        EventType = GetType().Name;
    }
}
