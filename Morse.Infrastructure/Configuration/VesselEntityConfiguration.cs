using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Morse.Core.Models.Vessel;

namespace Morse.Infrastructure.Configuration;

public class VesselEntityConfiguration : IEntityTypeConfiguration<VesselEntity>
{
    public void Configure(EntityTypeBuilder<VesselEntity> builder)
    {
        builder.HasKey(v => v.Id);
    }
}
