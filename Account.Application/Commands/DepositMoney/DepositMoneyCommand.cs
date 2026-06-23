using Account.Application.Abstractions;
using Shared.Kernel.Common;

namespace Account.Application.Commands.DepositMoney;

public sealed record DepositMoneyCommand(Guid AccountId, decimal Amount) : ICommand;
