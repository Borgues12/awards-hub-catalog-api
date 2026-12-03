namespace AwardsHub.Catalog.Domain;

public sealed class Work
{
    public Guid Id { get; set; }
    public required string Type { get; set; }
    public required string Title { get; set; }
    public int? Year { get; set; }
    public string? OriginalTitle { get; set; }
    public string? ShortDescription { get; set; }

    public ICollection<NominationParticipant> NominationParticipants { get; set; } = [];
}