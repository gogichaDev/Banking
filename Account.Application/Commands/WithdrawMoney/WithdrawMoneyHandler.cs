using Account.Application.Specifications;
using Account.Domain.Entities;
using Account.Domain.Enums;
using Account.Domain.valueObjects;
using MediatR;
using Shared.Kernel.Common;
using Shared.Kernel.Repository;

namespace Account.Application.Commands.WithdrawMoney;

public class WithdrawMoneyHandler : IRequestHandler<WithdrawMoneyCommand, Result>
{
    private readonly IRepository<BankAccount> _repository;

    public WithdrawMoneyHandler(IRepository<BankAccount> repository)
    {
        _repository = repository;
    }

    public async Task<Result> Handle(WithdrawMoneyCommand request, CancellationToken cancellationToken)
    {
        var account = await _repository.GetForUpdateAsync(new AccountByIdSpec(request.AccountId), cancellationToken);
        if (account is null) return Result.NotFound("Account not found");

        var myWithdrawMoney = Money.Create(request.Amount, CurrencyCode.GEL);
        if (!myWithdrawMoney.IsSuccess) return Result.Failure(myWithdrawMoney.Error!);

        var result = account.Withdraw(myWithdrawMoney.Value!);
        if (!result.IsSuccess) return result;

        await _repository.UpdateAsync(account, cancellationToken);

        return Result.Success();
    }
}
