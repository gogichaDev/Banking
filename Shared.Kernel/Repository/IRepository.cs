using Shared.Kernel.Entities;
using Shared.Kernel.Specifications;

namespace Shared.Kernel.Repository;

public interface IRepository<T> : IQueryRepository<T> where T : AggregateRoot   
{
    Task<T?> GetForUpdateAsync(ISpecification<T> spec, CancellationToken ct = default);
    Task<List<T>> GetListForUpdateAsync(ISpecification<T> spec, CancellationToken ct = default);
    Task AddAsync(T entity, CancellationToken ct = default);
    Task UpdateAsync(T entity, CancellationToken ct = default);
    Task DeleteAsync(T entity, CancellationToken ct = default);

}
