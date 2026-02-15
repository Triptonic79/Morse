using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Morse.Core.Models.Global;

namespace Morse.Infrastructure.Configuration;

public class PasTenantConfiguration : IEntityTypeConfiguration<PasTenant>
{
    public void Configure(EntityTypeBuilder<PasTenant> builder)
    {
        builder.HasKey(p => p.Id);
        builder.HasMany(p => p.Companies)
               .WithOne(c => c.PasTenant)
               .HasForeignKey(c => c.PasTenantId);
    }
}
