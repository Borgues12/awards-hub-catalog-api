using AwardsHub.Catalog.Contracts.Ceremonies;
using Dapper;
using Npgsql;

namespace AwardsHub.Catalog.Features.Ceremonies.ListCeremonies;

public sealed class ListCeremoniesQuery(NpgsqlDataSource dataSource)
{
    public async Task<IReadOnlyList<CeremonyDto>> ExecuteAsync(CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT id, name, slug, domain, venue, official_site AS "OfficialSite"
            FROM catalog.ceremony
            ORDER BY name;
            """;

        await using var connection = await dataSource.OpenConnectionAsync(cancellationToken);
        var rows = await connection.QueryAsync<CeremonyDto>(new CommandDefinition(sql, cancellationToken: cancellationToken));
        return rows.ToList();
    }
}