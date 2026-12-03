namespace AwardsHub.Catalog.Domain;

public sealed class Nomination
{
    public Guid Id { get; set; }
    public Guid CategoryId { get; set; }
    public bool IsWinner { get; set; }
    public required string Status { get; set; }
    public string? Note { get; set; }

    public Category? Category { get; set; }
    public ICollection<NominationParticipant> Participants { get; set; } = [];
}