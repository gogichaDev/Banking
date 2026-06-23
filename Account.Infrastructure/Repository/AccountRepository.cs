using Account.Application.Interfaces;
using Account.Domain.Entities;
using Account.Infrastructure.Persistence;
using Account.Infrastructure.Specifications;
using Microsoft.EntityFrameworkCore;
using Shared.Kernel.Common.Pagination;
using Shared.Kernel.Specifications;

namespace Account.Infrastructure.Repository;

public class AccountRepository : IAccountRepository
{
    private readonly BankingDbContext bankingDbContext;

    public AccountRepository(BankingDbContext bankingDbContext)
    {
        this.bankingDbContext = bankingDbContext;
    }

    private IQueryable<BankAccount> ApplySpec(ISpecification<BankAccount> spec, bool asNoTracking)
    {
        var query = asNoTracking
            ? bankingDbContext.BankAccounts.AsNoTracking()
            : bankingDbContext.BankAccounts.AsQueryable();

        return SpecificationEvaluator.GetQuery(query, spec);
    }

    public async Task AddAsync(BankAccount entity, CancellationToken ct = default)
    {
        await bankingDbContext.BankAccounts.AddAsync(entity, ct);
    }

    public async Task<long> CountAsync(ISpecification<BankAccount> spec, CancellationToken ct = default)
    {
        return await ApplySpec(spec, asNoTracking: true).LongCountAsync(ct);
    }

    public Task DeleteAsync(BankAccount entity, CancellationToken ct = default)
    {
        bankingDbContext.BankAccounts.Remove(entity);

        return Task.CompletedTask;
    }

    public async Task<bool> ExistAsync(ISpecification<BankAccount> spec, CancellationToken ct = default)
    {
        return await ApplySpec(spec, asNoTracking: true).AnyAsync(ct);
    }

    public async Task<BankAccount?> GetAsync(ISpecification<BankAccount> spec, CancellationToken ct = default)
    {
        return await ApplySpec(spec, asNoTracking: true).FirstOrDefaultAsync(ct);
    }

    public async Task<BankAccount?> GetByAccountNumberAsync(string accountNumber, CancellationToken ct = default)
    {
        return await bankingDbContext.BankAccounts
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.AccountNumber == accountNumber, ct);
    }

    public async Task<BankAccount?> GetByIdAsync(Guid accountId, CancellationToken ct = default)
    {
        return await bankingDbContext.BankAccounts
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == accountId, ct);
    }

    public async Task<List<BankAccount>> GetByUserIdAsync(Guid userId, CancellationToken ct = default)
    {
        return await bankingDbContext.BankAccounts
            .AsNoTracking()
            .Where(x => x.UserId == userId)
            .ToListAsync(ct);
    }

    public async Task<BankAccount?> GetForUpdateAsync(ISpecification<BankAccount> spec, CancellationToken ct = default)
    {
        return await ApplySpec(spec, asNoTracking: false).FirstOrDefaultAsync(ct);
    }

    public async Task<List<BankAccount>> GetListAsync(ISpecification<BankAccount> spec, CancellationToken ct = default)
    {
        return await ApplySpec(spec, asNoTracking: true).ToListAsync(ct);
    }

    public async Task<List<BankAccount>> GetListForUpdateAsync(ISpecification<BankAccount> spec, CancellationToken ct = default)
    {
        return await ApplySpec(spec, asNoTracking: false).ToListAsync(ct);
    }

    public async Task<PagedList<BankAccount>> GetListPaginationAsync(ISpecification<BankAccount> spec, int pageIndex, int pageSize, CancellationToken ct = default)
    {
        var query = ApplySpec(spec, asNoTracking: true);

        var totalCount = await query.CountAsync(ct);

        if (spec.OrderBy is null && spec.OrderByDescending is null)
            query = query.OrderBy(x => x.Id);

        var items = await query
            .Skip(pageIndex * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return new PagedList<BankAccount>(new PagingDetails(pageIndex, pageSize, totalCount), items);
    }

    public Task UpdateAsync(BankAccount entity, CancellationToken ct = default)
    {
        bankingDbContext.BankAccounts.Update(entity);

        return Task.CompletedTask;
    }
}
