using AwardsHub.Catalog.Features.Ceremonies.ListCeremonies;

namespace AwardsHub.Catalog.Api.Features.Ceremonies;

public static class ListCeremoniesEndpoint
{
    public static IEndpointRouteBuilder MapListCeremonies(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/ceremonies", async (ListCeremoniesQuery query, CancellationToken cancellationToken) =>
            Results.Ok(await query.ExecuteAsync(cancellationToken)));

        return endpoints;
    }
}