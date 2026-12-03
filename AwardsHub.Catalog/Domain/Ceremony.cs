namespace AwardsHub.Catalog.Domain;

public sealed class Ceremony
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public required string Slug { get; set; }
    public string? Domain { get; set; }
    public string? Venue { get; set; }
    public string? OfficialSite { get; set; }

    public ICollection<Edition> Editions { get; set; } = [];
}