using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Morse.Core.Models.Company;

namespace Morse.Infrastructure.Configuration;

public class CompanyEntityConfiguration : IEntityTypeConfiguration<CompanyEntity>
{
    public void Configure(EntityTypeBuilder<CompanyEntity> builder)
    {
        builder.HasKey(c => c.Id);
        builder.HasMany(c => c.Vessels)
               .WithOne(v => v.Company)
               .HasForeignKey(v => v.CompanyId);
    }
}
