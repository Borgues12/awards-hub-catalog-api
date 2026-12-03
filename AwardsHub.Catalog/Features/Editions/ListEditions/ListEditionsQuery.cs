using AwardsHub.Catalog.Contracts.Editions;
using Dapper;
using Npgsql;

namespace AwardsHub.Catalog.Features.Editions.ListEditions;

public sealed class ListEditionsQuery(NpgsqlDataSource dataSource)
{
    public async Task<IReadOnlyList<EditionDto>> ExecuteAsync(string ceremonySlug, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT e.id, e.ceremony_id AS "CeremonyId", e.year, e.starts_at AS "StartsAt", e.status
            FROM catalog.edition e
            INNER JOIN catalog.ceremony c ON c.id = e.ceremony_id
            WHERE c.slug = @ceremonySlug
            ORDER BY e.year DESC;
            """;

        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        var rows = await connection.QueryAsync<EditionDto>(
            new CommandDefinition(sql, new { ceremonySlug }, cancellationToken: cancellationToken));
        return rows.ToList();
    }
}