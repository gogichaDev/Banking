using Account.Domain.Entities;

namespace Account.Application.DTOs;

public static class BankAccountMappingExtensions
{
    public static AccountDto ToDto(this BankAccount account) =>
        new AccountDto(
            account.Id,
            account.AccountNumber,
            account.AccountType.ToString(),
            account.Balance.Amount,
            account.Balance.Currency.ToString(),
            account.UserId,
            account.IsActive
        );

    public static List<AccountDto> ToDtoList(this List<BankAccount> accounts)
        => accounts.Select(a => a.ToDto()).ToList();
}
