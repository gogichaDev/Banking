using Account.Application.Abstractions;
using Account.Application.DTOs;
using MediatR;
using Shared.Kernel.Common;

namespace Account.Application.Queries.GetAccountById;

public sealed record GetAccountByIdQuery(Guid AccountId) : IQuery<AccountDto>;
