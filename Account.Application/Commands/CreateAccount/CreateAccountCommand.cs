using Account.Application.Abstractions;
using Account.Domain.Enums;

namespace Account.Application.Commands.CreateAccount;

public sealed record CreateAccountCommand(string AccountNumber, AccountType AccountType, Guid UserId) : ICommand<Guid>;
