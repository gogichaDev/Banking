using Account.Domain.Enums;
using Account.Domain.Events;
using Account.Domain.valueObjects;
using Shared.Kernel.Common;
using Shared.Kernel.Entities;
using Shared.Kernel.Guard;

namespace Account.Domain.Entities;

public class BankAccount : AggregateRoot
{
    public string AccountNumber { get; private set; } = null!;
    public AccountType AccountType { get; private set; }
    public Money Balance { get; private set; } = null!;
    public DateTime UpdatedAt { get; private set; }
    public Guid UserId { get; private set; }
    public bool IsActive { get; private set; }

    private BankAccount() { }
    private BankAccount(string accountNumber,
    AccountType accountType,
    Guid userId,
    Money balance)
    {
        AccountNumber = accountNumber;
        AccountType = accountType;
        UpdatedAt = DateTime.UtcNow;
        UserId = userId;
        Balance = balance;
        IsActive = true;
    }

    public Result Deposit(Money amount)
    {
        if (!IsActive) return Result.Failure("Account is deactivated");

        var result = Balance.Add(amount);
        if (!result.IsSuccess) return result;
        Balance = result.Value!;

        AddDomainEvent(new MoneyDepositedEvent(UserId, amount.Amount, AccountNumber));
        UpdatedAt = DateTime.UtcNow;

        return Result.Success();
    }
    public Result Withdraw(Money amount)
    {
        if (!IsActive) return Result.Failure("Account is deactivated");

        if (Balance.Amount < amount.Amount)
            return Result.Failure("Insufficient funds");

        var result = Balance.Subtract(amount);
        if (!result.IsSuccess) return result;
        Balance = result.Value!;
        AddDomainEvent(new MoneyWithdrawnEvent(UserId, amount.Amount, AccountNumber));
        UpdatedAt = DateTime.UtcNow;

        return Result.Success();
    }

    public static Result<BankAccount> Create(string accountNumber, AccountType accountType, Guid userId)
    {
        return Guard.AgainstEmptyGuid(userId, "UserId is Empty")
          .Then(() => Guard.AgainstNullOrEmpty(accountNumber, "Account number not be null"))
         .Then<BankAccount>(() =>
         {
            var result = Money.Create(0, CurrencyCode.GEL);
            if (!result.IsSuccess) return Result<BankAccount>.Failure(result.Error!);
            var account = new BankAccount(accountNumber, accountType, userId, result.Value!);
            account.AddDomainEvent(new AccountCreatedEvent(userId, account.Id));
            return Result<BankAccount>.Success(account);
         });
    }

    public Result Deactivate()
    {
        if (!IsActive) return Result.Failure("Account is already deactivated");
        
        IsActive = false;
        UpdatedAt = DateTime.UtcNow;

        return Result.Success();
    }

}
