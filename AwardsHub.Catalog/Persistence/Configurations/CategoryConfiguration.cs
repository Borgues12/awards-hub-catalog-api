using AwardsHub.Catalog.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AwardsHub.Catalog.Persistence.Configurations;

internal sealed class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("category");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.EditionId).HasColumnName("edition_id");
        builder.Property(x => x.Name).HasColumnName("name").IsRequired();
        builder.Property(x => x.ExpectedNomineeType).HasColumnName("expected_nominee_type").IsRequired();
        builder.Property(x => x.SortOrder).HasColumnName("sort_order");
        builder.Property(x => x.CanonicalCategoryId).HasColumnName("canonical_category_id");

        builder.HasOne(x => x.Edition)
            .WithMany(x => x.Categories)
            .HasForeignKey(x => x.EditionId);
    }
}