using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Morse.Infrastructure.Data;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<MorseDbContext>
{
    public MorseDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<MorseDbContext>();
        optionsBuilder.UseSqlite("Data Source=morse_design.db");
        return new MorseDbContext(optionsBuilder.Options);
    }
}
