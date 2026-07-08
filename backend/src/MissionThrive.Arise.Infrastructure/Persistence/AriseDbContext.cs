using Microsoft.EntityFrameworkCore;
using MissionThrive.Arise.Domain.Entities;

namespace MissionThrive.Arise.Infrastructure.Persistence;

public class AriseDbContext : DbContext
{
    public AriseDbContext(DbContextOptions<AriseDbContext> options) : base(options)
    {
    }

    public DbSet<Registration> Registrations => Set<Registration>();

    public DbSet<RegistrationEngagement> RegistrationEngagements => Set<RegistrationEngagement>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AriseDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
