using AwardsHub.Catalog.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AwardsHub.Catalog.Persistence.Configurations;

internal sealed class CeremonyConfiguration : IEntityTypeConfiguration<Ceremony>
{
    public void Configure(EntityTypeBuilder<Ceremony> builder)
    {
        builder.ToTable("ceremony");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.Name).HasColumnName("name").IsRequired();
        builder.Property(x => x.Slug).HasColumnName("slug").IsRequired();
        builder.Property(x => x.Domain).HasColumnName("domain");
        builder.Property(x => x.Venue).HasColumnName("venue");
        builder.Property(x => x.OfficialSite).HasColumnName("official_site");

        builder.HasIndex(x => x.Slug).IsUnique();
    }
}