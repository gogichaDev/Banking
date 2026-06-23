using Account.Application.Abstractions;
using Shared.Kernel.Common;

namespace Account.Application.Commands.WithdrawMoney;

public sealed record WithdrawMoneyCommand(Guid AccountId, decimal Amount) : ICommand;
