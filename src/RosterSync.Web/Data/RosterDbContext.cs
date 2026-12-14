using Microsoft.EntityFrameworkCore;

namespace RosterSync.Web.Data;

public class RosterDbContext : DbContext
{
    public RosterDbContext(DbContextOptions<RosterDbContext> options) : base(options)
    {
    }

    public DbSet<PersonRow> People => Set<PersonRow>();
    public DbSet<AccountRow> Accounts => Set<AccountRow>();
    public DbSet<RunRow> Runs => Set<RunRow>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // One row per employee number, on both sides. An account with no
        // employee number is allowed, and there can be many of those.
        modelBuilder.Entity<PersonRow>().HasIndex(p => p.EmployeeNumber).IsUnique();
        modelBuilder.Entity<AccountRow>().HasIndex(a => a.EmployeeNumber).IsUnique();

        // Store the kind of change as a word, so the table can be read by eye.
        modelBuilder.Entity<RunChangeRow>().Property(c => c.Kind).HasConversion<string>();
        modelBuilder.Entity<RunRow>().Property(r => r.TriggeredBy).HasConversion<string>();
    }
}
