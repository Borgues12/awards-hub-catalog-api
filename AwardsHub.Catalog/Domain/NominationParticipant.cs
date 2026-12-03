namespace AwardsHub.Catalog.Domain;

public sealed class NominationParticipant
{
    public Guid Id { get; set; }
    public Guid NominationId { get; set; }
    public Guid? PersonId { get; set; }
    public Guid? WorkId { get; set; }
    public required string Role { get; set; }
    public int SortOrder { get; set; }

    public Nomination? Nomination { get; set; }
    public Person? Person { get; set; }
    public Work? Work { get; set; }
}