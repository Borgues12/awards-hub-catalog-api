using AwardsHub.Catalog.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AwardsHub.Catalog.Persistence.Configurations;

internal sealed class EditionConfiguration : IEntityTypeConfiguration<Edition>
{
    public void Configure(EntityTypeBuilder<Edition> builder)
    {
        builder.ToTable("edition");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.CeremonyId).HasColumnName("ceremony_id");
        builder.Property(x => x.Year).HasColumnName("year");
        builder.Property(x => x.StartsAt).HasColumnName("starts_at");
        builder.Property(x => x.Status).HasColumnName("status").IsRequired();

        builder.HasIndex(x => new { x.CeremonyId, x.Year }).IsUnique();

        builder.HasOne(x => x.Ceremony)
            .WithMany(x => x.Editions)
            .HasForeignKey(x => x.CeremonyId);
    }
}