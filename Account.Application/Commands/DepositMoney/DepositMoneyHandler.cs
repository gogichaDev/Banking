using Account.Application.Specifications;
using Account.Domain.Entities;
using Account.Domain.Enums;
using Account.Domain.valueObjects;
using MediatR;
using Shared.Kernel.Common;
using Shared.Kernel.Repository;

namespace Account.Application.Commands.DepositMoney;

public class DepositMoneyHandler : IRequestHandler<DepositMoneyCommand, Result>
{
    private readonly IRepository<BankAccount> _repository;
public DepositMoneyHandler(IRepository<BankAccount> repository)
    {
        _repository = repository;
    }

    public async Task<Result> Handle(DepositMoneyCommand request, CancellationToken cancellationToken)
    {
        var account = await _repository.GetForUpdateAsync(new AccountByIdSpec(request.AccountId), cancellationToken);
        if (account is null) return Result.NotFound("Account not found");

        var myDepositMoney = Money.Create(request.Amount, CurrencyCode.GEL);
        if (!myDepositMoney.IsSuccess) return Result.Failure(myDepositMoney.Error!);

        var result = account.Deposit(myDepositMoney.Value!);
        if (!result.IsSuccess) return result;

        await _repository.UpdateAsync(account, cancellationToken);

        return Result.Success();
    }
}
