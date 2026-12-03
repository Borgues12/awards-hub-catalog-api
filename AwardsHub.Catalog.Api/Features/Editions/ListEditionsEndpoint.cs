using AwardsHub.Catalog.Features.Editions.ListEditions;
using Microsoft.AspNetCore.Mvc;

namespace AwardsHub.Catalog.Api.Features.Editions;

public static class ListEditionsEndpoint
{
    public static IEndpointRouteBuilder MapListEditions(this IEndpointRouteBuilder endpoints)
    {
        endpoints.MapGet("/editions", async ([FromQuery] string? ceremony, ListEditionsQuery query, CancellationToken cancellationToken) =>
        {
            if (string.IsNullOrWhiteSpace(ceremony))
            {
                return Results.BadRequest(new { error = "Query parameter 'ceremony' is required." });
            }

            return Results.Ok(await query.ExecuteAsync(ceremony, cancellationToken));
        });

        return endpoints;
    }
}