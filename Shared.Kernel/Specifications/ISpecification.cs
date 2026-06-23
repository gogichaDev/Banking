using Shared.Kernel.Common;
using System.Linq.Expressions;

namespace Shared.Kernel.Specifications;

public interface ISpecification<T>
{
    Expression<Func<T,bool>>? Criteria { get; }
    Expression<Func<T, object>>? OrderBy { get; }
    Expression<Func<T, object>>? OrderByDescending { get; }
    List<Expression<Func<T, object>>> Includes { get; } 

}

public interface ISpecification<T, TResult> : ISpecification<T>
{
    Expression<Func<T, TResult>>? Select { get; }
}
