using AwardsHub.Catalog.Features.Editions.GetEditionNominations;

namespace AwardsHub.Catalog.Api.Features.Editions;

public static class GetEditionNominationsEndpoint
{
    public static IEndpointRouteBuilder MapGetEditionNominations(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/editions/{id:guid}/nominations", async (Guid id, GetEditionNominationsQuery query, CancellationToken cancellationToken) =>
        {
            var result = await query.ExecuteAsync(id, cancellationToken);
            return result is null ? Results.NotFound() : Results.Ok(result);
        });

        return endpoints;
    }
}