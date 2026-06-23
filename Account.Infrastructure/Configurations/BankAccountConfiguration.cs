using Account.Domain.Entities;
using Account.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Account.Infrastructure.Configurations;

public class BankAccountConfiguration : IEntityTypeConfiguration<BankAccount>
{
    public void Configure(EntityTypeBuilder<BankAccount> builder)
    {
        builder.HasKey(x => x.Id);

        // Optimistic Concurrency PostgreSQL-ის xmin სვეტით.
        // Version გამოყენებულია როგორც Shadow Property, რადგან ეს დომენის ნაწილი არ არის.
        // შეგვეძლო Domain Entity-ში public uint Version { get; private set; } დამატება,
        // მაგრამ ეს ინფრასტრუქტურულ დეტალს შეიტანდა დომენის მოდელში.
        // გასაუბრების თემა იყო

        builder.Property<uint>("Version")
            .HasColumnName("xmin")
            .HasColumnType("xid")
            .ValueGeneratedOnAddOrUpdate()
            .IsConcurrencyToken();

        builder.Property(x => x.UserId);
        builder.HasIndex(x => x.AccountNumber).IsUnique();
        builder.Property(at => at.AccountType);
        builder.OwnsOne(x => x.Balance, money =>
        {
            money.Property(m => m.Amount).HasColumnName("Balance");
            money.Property(m => m.Currency).HasColumnName("Currency");
        });
        builder.Property(x => x.CreatedAt);
        builder.Property(x => x.UpdatedAt);
        builder.Property(x => x.IsActive);    
    }

   
}
