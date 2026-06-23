using Account.Domain.Entities;
using Shared.Kernel.Repository;

namespace Account.Application.Interfaces
{
    public interface IAccountRepository : IRepository<BankAccount>
    {
        Task<BankAccount?> GetByAccountNumberAsync(string accountNumber, CancellationToken ct = default);
        Task<BankAccount?> GetByIdAsync(Guid accountId, CancellationToken ct = default);
        Task<List<BankAccount>> GetByUserIdAsync(Guid userId, CancellationToken ct = default);
    }
}
