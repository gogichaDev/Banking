using Account.Application.Interfaces;
using MediatR;
using Shared.Kernel.Common;

namespace Account.Application.Commands.DeactivateAccount;

public class DeactivateAccountHandler : IRequestHandler<DeactivateAccountCommand, Result>
{
    private readonly IAccountRepository _accountRepository;

    public DeactivateAccountHandler(IAccountRepository accountRepository)
    {
        _accountRepository = accountRepository;
    }

    public async Task<Result> Handle(DeactivateAccountCommand request, CancellationToken cancellationToken)
    {
        var account = await _accountRepository.GetByIdAsync(request.AccountId, cancellationToken);
        if (account is null) return Result.NotFound("Account not found");

        var result = account.Deactivate();

        if (!result.IsSuccess) return result;

        await _accountRepository.UpdateAsync(account, cancellationToken);

        return Result.Success();
    }
}
