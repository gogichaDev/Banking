using Account.Application.Abstractions;
using Account.Application.DTOs;
using Shared.Kernel.Common;

namespace Account.Application.Queries.GetAccountsByUserId
{
    public sealed record GetAccountsByUserIdQuery(Guid UserId) : IQuery<List<AccountDto>>;
    
}
