using MediatR;

namespace Shared.Kernel.Interface;

public interface IDomainEvent : INotification
{
    public Guid Id { get; }
    public string EventType { get; }
    public DateTime CreatedAt { get; }
}
