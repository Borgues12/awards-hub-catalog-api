namespace AwardsHub.Catalog.Domain;

public sealed class ExternalLink
{
    public Guid Id { get; set; }
    public required string EntityType { get; set; }
    public Guid EntityId { get; set; }
    public required string Source { get; set; }
    public required string ExternalId { get; set; }
    public required string Url { get; set; }
}