namespace AwardsHub.Catalog.Contracts.Editions;

public sealed record EditionNominationsDto(
    Guid EditionId,
    Guid CeremonyId,
    int Year,
    string Status,
    IReadOnlyList<CategoryNominationsDto> Categories);

public sealed record CategoryNominationsDto(
    Guid Id,
    string Name,
    string ExpectedNomineeType,
    int SortOrder,
    IReadOnlyList<NominationDto> Nominations);

public sealed record NominationDto(
    Guid Id,
    bool IsWinner,
    string Status,
    string? Note,
    IReadOnlyList<NominationParticipantDto> Participants);

public sealed record NominationParticipantDto(
    Guid Id,
    string Role,
    int SortOrder,
    PersonDto? Person,
    WorkDto? Work,
    IReadOnlyList<ExternalLinkDto> ExternalLinks);

public sealed record PersonDto(
    Guid Id,
    string Name,
    string Type);

public sealed record WorkDto(
    Guid Id,
    string Type,
    string Title,
    int? Year,
    string? OriginalTitle,
    string? ShortDescription);

public sealed record ExternalLinkDto(
    Guid Id,
    string EntityType,
    Guid EntityId,
    string Source,
    string ExternalId,
    string Url);