using Account.Application.Abstractions;
using Shared.Kernel.Common;

namespace Account.Application.Commands.DeactivateAccount;

public sealed record DeactivateAccountCommand(Guid AccountId) : ICommand;
