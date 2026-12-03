using System.Net.Http.Json;
using AwardsHub.Catalog.Contracts.Editions;
using AwardsHub.Catalog.Domain;
using AwardsHub.Catalog.Persistence;
using AwardsHub.Catalog.Persistence.Seed;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace AwardsHub.Catalog.IntegrationTests;

public sealed class CatalogIntegrationTests(CatalogApiFactory factory) : IClassFixture<CatalogApiFactory>
{
    [Fact]
    public async Task GetEditionNominations_ReturnsCompleteResponse()
    {
        var client = factory.CreateClient();

        var editions = await client.GetFromJsonAsync<List<EditionDto>>("/editions?ceremony=oscars");
        Assert.NotNull(editions);
        var edition = Assert.Single(editions);

        var response = await client.GetFromJsonAsync<EditionNominationsDto>($"/editions/{edition.Id}/nominations");

        Assert.NotNull(response);
        Assert.Equal(edition.Id, response.EditionId);
        Assert.Equal(2024, response.Year);
        Assert.Equal(4, response.Categories.Count);
        Assert.Equal(["Best Picture", "Best Director", "Best Original Score", "Best Original Screenplay"], response.Categories.Select(c => c.Name));
        Assert.All(response.Categories, c => Assert.Equal(c.SortOrder, c.SortOrder)); // sanity
        Assert.True(response.Categories.Select(c => c.SortOrder).SequenceEqual(response.Categories.Select(c => c.SortOrder).OrderBy(x => x)));

        var bestPicture = response.Categories[0];
        var winner = Assert.Single(bestPicture.Nominations, n => n.IsWinner);
        var participant = Assert.Single(winner.Participants);
        Assert.NotNull(participant.Work);
        Assert.Equal("Oppenheimer", participant.Work.Title);
        Assert.NotEmpty(participant.ExternalLinks);
    }

    [Fact]
    public async Task GetEditionNominations_ReturnsTieWithTwoWinners()
    {
        var client = factory.CreateClient();
        var editions = await client.GetFromJsonAsync<List<EditionDto>>("/editions?ceremony=oscars");
        var edition = Assert.Single(editions!);

        var response = await client.GetFromJsonAsync<EditionNominationsDto>($"/editions/{edition.Id}/nominations");
        var score = response!.Categories.Single(c => c.Name == "Best Original Score");

        var winners = score.Nominations.Where(n => n.IsWinner).ToList();
        Assert.Equal(2, winners.Count);
        Assert.All(winners, w => Assert.Equal("active", w.Status));
    }

    [Fact]
    public async Task Seed_IsIdempotent()
    {
        using var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
        var seeder = new CatalogSeeder(dbContext);
        var seedPath = Path.Combine(AppContext.BaseDirectory, "Seed", "oscars-96-example.json");

        await seeder.SeedFromFileAsync(seedPath);
        await seeder.SeedFromFileAsync(seedPath);

        Assert.Equal(1, await dbContext.Ceremonies.CountAsync());
        Assert.Equal(1, await dbContext.Editions.CountAsync());
        Assert.Equal(4, await dbContext.Categories.CountAsync());
        Assert.Equal(12, await dbContext.Nominations.CountAsync());
        Assert.Equal(13, await dbContext.NominationParticipants.CountAsync());
        Assert.Equal(3, await dbContext.Works.CountAsync());
        Assert.Equal(10, await dbContext.People.CountAsync());
        Assert.Equal(3, await dbContext.ExternalLinks.CountAsync());
    }

    [Fact]
    public async Task NominationParticipant_RejectsBothPersonAndWork()
    {
        using var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();

        var nominationId = await dbContext.Nominations.Select(n => n.Id).FirstAsync();
        var personId = await dbContext.People.Select(p => p.Id).FirstAsync();
        var workId = await dbContext.Works.Select(w => w.Id).FirstAsync();

        dbContext.NominationParticipants.Add(new NominationParticipant
        {
            Id = Guid.NewGuid(),
            NominationId = nominationId,
            PersonId = personId,
            WorkId = workId,
            Role = "invalid",
            SortOrder = 99
        });

        await Assert.ThrowsAsync<DbUpdateException>(() => dbContext.SaveChangesAsync());
    }

    [Fact]
    public async Task NominationParticipant_RejectsNeitherPersonNorWork()
    {
        using var scope = factory.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();

        var nominationId = await dbContext.Nominations.Select(n => n.Id).FirstAsync();

        dbContext.NominationParticipants.Add(new NominationParticipant
        {
            Id = Guid.NewGuid(),
            NominationId = nominationId,
            PersonId = null,
            WorkId = null,
            Role = "invalid",
            SortOrder = 99
        });

        await Assert.ThrowsAsync<DbUpdateException>(() => dbContext.SaveChangesAsync());
    }
}