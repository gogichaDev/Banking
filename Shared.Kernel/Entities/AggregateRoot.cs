using Shared.Kernel.Interface;

namespace Shared.Kernel.Entities;

public abstract class AggregateRoot : BaseEntity
{
    private readonly List<IDomainEvent> _domainEvent = new();

    public IReadOnlyList<IDomainEvent> GetDomainEvents() => _domainEvent.AsReadOnly();

    public void AddDomainEvent(IDomainEvent domainEvent) =>
        _domainEvent.Add(domainEvent);

    public void ClearDomainEvents() =>
        _domainEvent.Clear();
}
