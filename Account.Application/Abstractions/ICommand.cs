using MediatR;
using Shared.Kernel.Common;

namespace Account.Application.Abstractions;

public interface IBaseCommand { }
public interface ICommand : IRequest<Result> , IBaseCommand
{
}
public interface ICommand<TResponse>: IRequest<Result<TResponse>> , IBaseCommand
{
}
