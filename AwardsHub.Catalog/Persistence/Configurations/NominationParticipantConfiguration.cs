using AwardsHub.Catalog.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AwardsHub.Catalog.Persistence.Configurations;

internal sealed class NominationParticipantConfiguration : IEntityTypeConfiguration<NominationParticipant>
{
    public void Configure(EntityTypeBuilder<NominationParticipant> builder)
    {
        builder.ToTable("nomination_participant", t =>
            t.HasCheckConstraint(
                "ck_nomination_participant_person_or_work",
                "(person_id IS NOT NULL AND work_id IS NULL) OR (person_id IS NULL AND work_id IS NOT NULL)"));

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.NominationId).HasColumnName("nomination_id");
        builder.Property(x => x.PersonId).HasColumnName("person_id");
        builder.Property(x => x.WorkId).HasColumnName("work_id");
        builder.Property(x => x.Role).HasColumnName("role").IsRequired();
        builder.Property(x => x.SortOrder).HasColumnName("sort_order");

        builder.HasOne(x => x.Nomination)
            .WithMany(x => x.Participants)
            .HasForeignKey(x => x.NominationId);

        builder.HasOne(x => x.Person)
            .WithMany(x => x.NominationParticipants)
            .HasForeignKey(x => x.PersonId);

        builder.HasOne(x => x.Work)
            .WithMany(x => x.NominationParticipants)
            .HasForeignKey(x => x.WorkId);
    }
}