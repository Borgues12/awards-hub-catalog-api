using AwardsHub.Catalog.Domain;
using Microsoft.EntityFrameworkCore;

namespace AwardsHub.Catalog.Persistence;

public sealed class CatalogDbContext(DbContextOptions<CatalogDbContext> options) : DbContext(options)
{
    public DbSet<Ceremony> Ceremonies => Set<Ceremony>();
    public DbSet<Edition> Editions => Set<Edition>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Nomination> Nominations => Set<Nomination>();
    public DbSet<NominationParticipant> NominationParticipants => Set<NominationParticipant>();
    public DbSet<Work> Works => Set<Work>();
    public DbSet<Person> People => Set<Person>();
    public DbSet<ExternalLink> ExternalLinks => Set<ExternalLink>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("catalog");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CatalogDbContext).Assembly);
    }
}