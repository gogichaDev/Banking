using Shared.Kernel.Common.Pagination;
using Shared.Kernel.Entities;
using Shared.Kernel.Specifications;

namespace Shared.Kernel.Repository;

public interface IQueryRepository<T> where T : AggregateRoot
{
    Task<List<T>> GetListAsync(ISpecification<T> spec, CancellationToken ct = default);
    Task<PagedList<T>> GetListPaginationAsync(ISpecification<T> spec, int pageIndex, int pageSize, CancellationToken ct = default);
    Task<T?> GetAsync(ISpecification<T> spec, CancellationToken ct = default);
    Task<long> CountAsync(ISpecification<T> spec, CancellationToken ct = default);
    Task<bool> ExistAsync(ISpecification<T> spec, CancellationToken ct = default);

}
