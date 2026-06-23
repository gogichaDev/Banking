using Account.Application.DTOs;
using Account.Application.Interfaces;
using MediatR;
using Shared.Kernel.Common;

namespace Account.Application.Queries.GetAccountsByUserId;

public class GetAccountsByUserIdHandler : IRequestHandler<GetAccountsByUserIdQuery, Result<List<AccountDto>>>
{
    private readonly IAccountRepository _accountRepository;

    public GetAccountsByUserIdHandler(IAccountRepository accountRepository)
    {
        _accountRepository = accountRepository;
    }

    public async Task<Result<List<AccountDto>>> Handle(GetAccountsByUserIdQuery request, CancellationToken cancellationToken)
    {
        var accounts = await _accountRepository.GetByUserIdAsync(request.UserId, cancellationToken);
       
        return Result<List<AccountDto>>.Success(accounts.ToDtoList());
    }
}
