using Account.Application.Interfaces;
using Account.Domain.Entities;
using Account.Infrastructure.Persistence;
using Account.Infrastructure.Persistence.Interceptors;
using Account.Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shared.Kernel.Repository;
using Shared.Kernel.UOW;

namespace Account.Infrastructure.ServiceCollectionExtensions;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddScoped<DispatchDomainEventsInterceptor>();

        services.AddDbContext<BankingDbContext>((sp, options) =>
             options
                .UseNpgsql(configuration.GetConnectionString("DefaultConnection"))
                .AddInterceptors(sp.GetRequiredService<DispatchDomainEventsInterceptor>()));

        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<BankingDbContext>());
        services.AddScoped<IRepository<BankAccount>>(sp => sp.GetRequiredService<IAccountRepository>());

        return services;
    }
}
