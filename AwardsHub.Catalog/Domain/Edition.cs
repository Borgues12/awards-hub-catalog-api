namespace AwardsHub.Catalog.Domain;

public sealed class Edition
{
    public Guid Id { get; set; }
    public Guid CeremonyId { get; set; }
    public int Year { get; set; }
    public DateTimeOffset StartsAt { get; set; }
    public required string Status { get; set; }

    public Ceremony? Ceremony { get; set; }
    public ICollection<Category> Categories { get; set; } = [];
}