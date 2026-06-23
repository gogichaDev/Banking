using MediatR;
using Shared.Kernel.Common;

namespace Account.Application.Abstractions;

public interface IQuery<TResponse> : IRequest<Result<TResponse>>
{
}
