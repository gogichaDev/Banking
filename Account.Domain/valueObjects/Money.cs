using Account.Domain.Enums;
using Shared.Kernel.Common;
using Shared.Kernel.Guard;

namespace Account.Domain.valueObjects;

public sealed record Money
{
    public decimal Amount { get; }
    public CurrencyCode Currency { get; }

    private Money(decimal amount, CurrencyCode currency)
    {
        Amount = amount;
        Currency = currency;
    }

    public static Result<Money> Create(decimal amount, CurrencyCode currency) => 
        Guard.AgainstNegative(amount, "Amount cannot be negative")
                .Then<Money>(() => Result<Money>.Success(new Money(amount, currency)));
     
    

    public Result<Money> Add(Money other)
    {
       return Guard.AgainstInvalidAmount(other.Amount, "Amount must be greater than 0")
               .Then(() => Guard.AgainstMismatch<CurrencyCode>(Currency, other.Currency, "Currency mismatch"))
               .Then<Money>(() => Result<Money>.Success(new Money(Amount + other.Amount, Currency)));  
       
    }
        
    public Result<Money> Subtract(Money other)
    {
        return Guard.AgainstInvalidAmount(other.Amount, "Amount must be greater than 0")
               .Then(() => Guard.AgainstMismatch<CurrencyCode>(Currency, other.Currency, "Currency mismatch"))
               .Then(() => Guard.AgainstNegative(Amount - other.Amount, "Insufficient funds"))
               .Then<Money>(() => Result<Money>.Success(new Money(Amount - other.Amount, Currency)));
    }
        
}