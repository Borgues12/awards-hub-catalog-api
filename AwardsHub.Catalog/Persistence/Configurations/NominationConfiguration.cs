using AwardsHub.Catalog.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AwardsHub.Catalog.Persistence.Configurations;

internal sealed class NominationConfiguration : IEntityTypeConfiguration<Nomination>
{
    public void Configure(EntityTypeBuilder<Nomination> builder)
    {
        builder.ToTable("nomination");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.CategoryId).HasColumnName("category_id");
        builder.Property(x => x.IsWinner).HasColumnName("is_winner");
        builder.Property(x => x.Status).HasColumnName("status").IsRequired();
        builder.Property(x => x.Note).HasColumnName("note");

        builder.HasOne(x => x.Category)
            .WithMany(x => x.Nominations)
            .HasForeignKey(x => x.CategoryId);
    }
}