using Microsoft.EntityFrameworkCore;
using Scheduly.Domain.Entities;

namespace Scheduly.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public DbSet<Professional> Professionals => Set<Professional>();
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<AvailabilityRule> AvailabilityRules => Set<AvailabilityRule>();
    public DbSet<BlockedDate> BlockedDates => Set<BlockedDate>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<SessionNote> SessionNotes => Set<SessionNote>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
