using Account.Application.DTOs;
using Account.Application.Specifications;
using Account.Domain.Entities;
using MediatR;
using Shared.Kernel.Common;
using Account.Application.Interfaces;

namespace Account.Application.Queries.GetAccountById;

public class GetAccountByIdHandler : IRequestHandler<GetAccountByIdQuery, Result<AccountDto>>
{
    private readonly IAccountRepository _accountRepository;

    public GetAccountByIdHandler(IAccountRepository accountRepository)
    {
        _accountRepository = accountRepository;
    }

    public async Task<Result<AccountDto>> Handle(GetAccountByIdQuery request, CancellationToken cancellationToken)
    {
        var account = await _accountRepository.GetByIdAsync(request.AccountId, cancellationToken);
        if (account is null) return Result<AccountDto>.NotFound("Account not found");

        return Result<AccountDto>.Success(account.ToDto());
    }
}
