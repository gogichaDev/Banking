using MediatR;
using Shared.Kernel.Common;
using Shared.Kernel.Repository;
using Account.Domain.Entities;
using Account.Application.Interfaces;


namespace Account.Application.Commands.CreateAccount;

public class CreateAccountHandler : IRequestHandler<CreateAccountCommand, Result<Guid>>
{
    private readonly IAccountRepository _accountRepository;

    public CreateAccountHandler(IAccountRepository accountRepository)
    {
        _accountRepository = accountRepository;
    }

    public async Task<Result<Guid>> Handle(CreateAccountCommand request, CancellationToken cancellationToken)
    {
        var existsAcc = await _accountRepository.GetByAccountNumberAsync(request.AccountNumber, cancellationToken);
        if (existsAcc != null) return Result<Guid>.Conflict("Account number already exists");

        var result = BankAccount.Create(request.AccountNumber, request.AccountType, request.UserId);
        if (!result.IsSuccess) return Result<Guid>.Failure(result.Error!);
        
        await _accountRepository.AddAsync(result.Value!, cancellationToken);

        return Result<Guid>.Success(result.Value!.Id);
    }
}
