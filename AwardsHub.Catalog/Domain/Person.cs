namespace AwardsHub.Catalog.Domain;

public sealed class Person
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required string Type { get; set; }

    public ICollection<NominationParticipant> NominationParticipants { get; set; } = [];
}