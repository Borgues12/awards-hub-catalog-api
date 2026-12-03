using AwardsHub.Catalog.Contracts.Editions;
using Dapper;
using Npgsql;

namespace AwardsHub.Catalog.Features.Editions.GetEditionNominations;

public sealed class GetEditionNominationsQuery(NpgsqlDataSource dataSource)
{
    public async Task<EditionNominationsDto?> ExecuteAsync(Guid editionId, CancellationToken cancellationToken = default)
    {
        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);

        const string editionSql = """
            SELECT e.id, e.ceremony_id AS "CeremonyId", e.year, e.status
            FROM catalog.edition e
            WHERE e.id = @editionId;
            """;

        var edition = await connection.QuerySingleOrDefaultAsync<EditionRow>(
            new CommandDefinition(editionSql, new { editionId }, cancellationToken: cancellationToken));

        if (edition is null)
        {
            return null;
        }

        const string categoriesSql = """
            SELECT c.id, c.name, c.expected_nominee_type AS "ExpectedNomineeType", c.sort_order AS "SortOrder"
            FROM catalog.category c
            WHERE c.edition_id = @editionId
            ORDER BY c.sort_order, c.name;
            """;

        var categories = (await connection.QueryAsync<CategoryRow>(
            new CommandDefinition(categoriesSql, new { editionId }, cancellationToken: cancellationToken))).ToList();

        if (categories.Count == 0)
        {
            return new EditionNominationsDto(edition.Id, edition.CeremonyId, edition.Year, edition.Status, []);
        }

        var categoryIds = categories.Select(c => c.Id).ToArray();

        const string nominationsSql = """
            SELECT n.id, n.category_id AS "CategoryId", n.is_winner AS "IsWinner", n.status, n.note
            FROM catalog.nomination n
            WHERE n.category_id = ANY(@categoryIds)
            ORDER BY n.is_winner DESC, n.id;
            """;

        var nominations = (await connection.QueryAsync<NominationRow>(
            new CommandDefinition(nominationsSql, new { categoryIds }, cancellationToken: cancellationToken))).ToList();

        var nominationIds = nominations.Select(n => n.Id).ToArray();

        var participants = nominationIds.Length == 0
            ? []
            : (await connection.QueryAsync<ParticipantRow>(
                new CommandDefinition("""
                    SELECT
                        np.id,
                        np.nomination_id AS "NominationId",
                        np.role,
                        np.sort_order AS "SortOrder",
                        np.person_id AS "PersonId",
                        p.name AS "PersonName",
                        p.type AS "PersonType",
                        np.work_id AS "WorkId",
                        w.type AS "WorkType",
                        w.title AS "WorkTitle",
                        w.year AS "WorkYear",
                        w.original_title AS "WorkOriginalTitle",
                        w.short_description AS "WorkShortDescription"
                    FROM catalog.nomination_participant np
                    LEFT JOIN catalog.person p ON p.id = np.person_id
                    LEFT JOIN catalog.work w ON w.id = np.work_id
                    WHERE np.nomination_id = ANY(@nominationIds)
                    ORDER BY np.sort_order, np.id;
                    """, new { nominationIds }, cancellationToken: cancellationToken))).ToList();

        var entityIds = participants
            .SelectMany(p => new[] { (Guid?)p.NominationId, p.PersonId, p.WorkId })
            .Where(id => id.HasValue)
            .Select(id => id!.Value)
            .Distinct()
            .ToArray();

        var links = entityIds.Length == 0
            ? []
            : (await connection.QueryAsync<ExternalLinkDto>(
                new CommandDefinition("""
                    SELECT id, entity_type AS "EntityType", entity_id AS "EntityId", source, external_id AS "ExternalId", url
                    FROM catalog.external_link
                    WHERE entity_id = ANY(@entityIds)
                    ORDER BY source, external_id;
                    """, new { entityIds }, cancellationToken: cancellationToken))).ToList();

        var linksByEntity = links
            .GroupBy(l => l.EntityId)
            .ToDictionary(g => g.Key, g => (IReadOnlyList<ExternalLinkDto>)g.ToList());

        var participantsByNomination = participants
            .GroupBy(p => p.NominationId)
            .ToDictionary(g => g.Key, g => (IReadOnlyList<NominationParticipantDto>)g
                .Select(p => new NominationParticipantDto(
                    p.Id,
                    p.Role,
                    p.SortOrder,
                    p.PersonId.HasValue ? new PersonDto(p.PersonId.Value, p.PersonName!, p.PersonType!) : null,
                    p.WorkId.HasValue ? new WorkDto(p.WorkId.Value, p.WorkType!, p.WorkTitle!, p.WorkYear, p.WorkOriginalTitle, p.WorkShortDescription) : null,
                    CombineLinks(linksByEntity, p.NominationId, p.PersonId, p.WorkId)))
                .ToList());

        var nominationsByCategory = nominations
            .GroupBy(n => n.CategoryId)
            .ToDictionary(g => g.Key, g => (IReadOnlyList<NominationDto>)g
                .Select(n => new NominationDto(
                    n.Id,
                    n.IsWinner,
                    n.Status,
                    n.Note,
                    participantsByNomination.GetValueOrDefault(n.Id, [])))
                .ToList());

        var categoryDtos = categories
            .Select(c => new CategoryNominationsDto(
                c.Id,
                c.Name,
                c.ExpectedNomineeType,
                c.SortOrder,
                nominationsByCategory.GetValueOrDefault(c.Id, [])))
            .ToList();

        return new EditionNominationsDto(edition.Id, edition.CeremonyId, edition.Year, edition.Status, categoryDtos);
    }

    private static IReadOnlyList<ExternalLinkDto> CombineLinks(
        Dictionary<Guid, IReadOnlyList<ExternalLinkDto>> linksByEntity,
        Guid nominationId,
        Guid? personId,
        Guid? workId)
    {
        var result = new List<ExternalLinkDto>();
        AddLinks(result, linksByEntity, nominationId);
        if (personId.HasValue) AddLinks(result, linksByEntity, personId.Value);
        if (workId.HasValue) AddLinks(result, linksByEntity, workId.Value);
        return result;
    }

    private static void AddLinks(List<ExternalLinkDto> result, Dictionary<Guid, IReadOnlyList<ExternalLinkDto>> linksByEntity, Guid entityId)
    {
        if (linksByEntity.TryGetValue(entityId, out var links))
        {
            result.AddRange(links);
        }
    }

    private sealed record EditionRow(Guid Id, Guid CeremonyId, int Year, string Status);
    private sealed record CategoryRow(Guid Id, string Name, string ExpectedNomineeType, int SortOrder);
    private sealed record NominationRow(Guid Id, Guid CategoryId, bool IsWinner, string Status, string? Note);
    private sealed record ParticipantRow(
        Guid Id,
        Guid NominationId,
        string Role,
        int SortOrder,
        Guid? PersonId,
        string? PersonName,
        string? PersonType,
        Guid? WorkId,
        string? WorkType,
        string? WorkTitle,
        int? WorkYear,
        string? WorkOriginalTitle,
        string? WorkShortDescription);
}