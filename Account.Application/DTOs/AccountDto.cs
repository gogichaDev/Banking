using Account.Domain.Enums;
using Account.Domain.valueObjects;

namespace Account.Application.DTOs;

public sealed record AccountDto(
    Guid Id,
    string AccountNumber,
    string AccountType,
    decimal Balance,
    string Currency,
    Guid UserId,
    bool IsActive
    );

