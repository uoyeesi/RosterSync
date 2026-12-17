using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace RosterSync.Web.Data;

/// <summary>
/// The demo's tables, and the sign-in tables that ASP.NET Core Identity adds
/// (AspNetUsers and the rest). The sign-ins are the people who use this app;
/// they have nothing to do with the accounts the sync looks after.
/// </summary>
public class RosterDbContext : IdentityDbContext<IdentityUser>
{
    public RosterDbContext(DbContextOptions<RosterDbContext> options) : base(options)
    {
    }

    public DbSet<PersonRow> People => Set<PersonRow>();
    public DbSet<AccountRow> Accounts => Set<AccountRow>();
    public DbSet<RunRow> Runs => Set<RunRow>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Identity's tables first: it sets up their keys and indexes itself.
        base.OnModelCreating(modelBuilder);

        // One row per employee number, on both sides. An account with no
        // employee number is allowed, and there can be many of those.
        modelBuilder.Entity<PersonRow>().HasIndex(p => p.EmployeeNumber).IsUnique();
        modelBuilder.Entity<AccountRow>().HasIndex(a => a.EmployeeNumber).IsUnique();

        // Store the kind of change as a word, so the table can be read by eye.
        modelBuilder.Entity<RunChangeRow>().Property(c => c.Kind).HasConversion<string>();
        modelBuilder.Entity<RunRow>().Property(r => r.TriggeredBy).HasConversion<string>();
    }
}
