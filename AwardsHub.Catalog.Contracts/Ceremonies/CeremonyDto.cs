namespace AwardsHub.Catalog.Contracts.Ceremonies;

public sealed record CeremonyDto(
    Guid Id,
    string Name,
    string Slug,
    string? Domain,
    string? Venue,
    string? OfficialSite);