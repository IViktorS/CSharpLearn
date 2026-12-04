using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Basics.Block12.SchemaMigrations;

public sealed class MigrationStationContext(DbContextOptions<MigrationStationContext> options)
    : DbContext(options)
{
    public DbSet<Panel> Panels => Set<Panel>();
    public DbSet<Led> Leds => Set<Led>();
}

public sealed class Panel
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string? Location { get; set; }
    public List<Led> Leds { get; } = new();
}

public sealed class Led
{
    public int Id { get; set; }
    public int PanelId { get; set; }
    public Panel Panel { get; set; } = null!;
}

public sealed class MigrationStationContextFactory : IDesignTimeDbContextFactory<MigrationStationContext>
{
    public MigrationStationContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<MigrationStationContext>()
            .UseSqlite("Data Source=:memory:")
            .Options;

        return new MigrationStationContext(options);
    }
}
