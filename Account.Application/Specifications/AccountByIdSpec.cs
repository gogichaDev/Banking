using Account.Domain.Entities;
using Shared.Kernel.Specifications;

namespace Account.Application.Specifications;

public class AccountByIdSpec : BaseSpecification<BankAccount>
{
    public AccountByIdSpec(Guid accountId)
    {
        AddCriteria(a => a.Id == accountId);
    }
}
