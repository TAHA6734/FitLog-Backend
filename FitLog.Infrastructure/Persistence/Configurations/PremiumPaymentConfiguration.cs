using FitLog.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FitLog.Infrastructure.Persistence.Configurations;

public class PremiumPaymentConfiguration : IEntityTypeConfiguration<PremiumPayment>
{
    public void Configure(EntityTypeBuilder<PremiumPayment> builder)
    {
        builder.Property(p => p.Amount).HasColumnType("decimal(10,2)");

        builder.HasOne(p => p.User)
        .WithMany()
        .HasForeignKey(p => p.UserId)
        .OnDelete(DeleteBehavior.Restrict);
    }
}




