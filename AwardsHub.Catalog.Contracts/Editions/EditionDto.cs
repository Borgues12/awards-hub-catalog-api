namespace AwardsHub.Catalog.Contracts.Editions;

public sealed record EditionDto(
    Guid Id,
    Guid CeremonyId,
    int Year,
    DateTime StartsAt,
    string Status);