using System.Text.Json;
using AwardsHub.Catalog.Domain;
using Microsoft.EntityFrameworkCore;

namespace AwardsHub.Catalog.Persistence.Seed;

public sealed class CatalogSeeder(CatalogDbContext dbContext)
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task SeedFromFileAsync(string path, CancellationToken cancellationToken = default)
    {
        var json = await File.ReadAllTextAsync(path, cancellationToken);
        var seed = JsonSerializer.Deserialize<SeedDocument>(json, JsonOptions)
            ?? throw new InvalidOperationException("Seed JSON could not be deserialized.");

        var existingEdition = await dbContext.Editions
            .Include(e => e.Ceremony)
            .AnyAsync(e => e.Ceremony != null && e.Ceremony.Slug == seed.Ceremony.Slug && e.Year == seed.Edition.Year, cancellationToken);

        if (existingEdition)
        {
            return;
        }

        var ceremony = new Ceremony
        {
            Id = Guid.NewGuid(),
            Name = seed.Ceremony.Name,
            Slug = seed.Ceremony.Slug,
            Domain = seed.Ceremony.Domain,
            Venue = seed.Ceremony.Venue,
            OfficialSite = seed.Ceremony.OfficialSite
        };

        var edition = new Edition
        {
            Id = Guid.NewGuid(),
            CeremonyId = ceremony.Id,
            Year = seed.Edition.Year,
            StartsAt = seed.Edition.StartsAt,
            Status = seed.Edition.Status
        };

        dbContext.Ceremonies.Add(ceremony);
        dbContext.Editions.Add(edition);

        foreach (var categorySeed in seed.Categories)
        {
            var category = new Category
            {
                Id = Guid.NewGuid(),
                EditionId = edition.Id,
                Name = categorySeed.Name,
                ExpectedNomineeType = categorySeed.ExpectedNomineeType,
                SortOrder = categorySeed.SortOrder
            };
            dbContext.Categories.Add(category);

            foreach (var nominationSeed in categorySeed.Nominations)
            {
                var nomination = new Nomination
                {
                    Id = Guid.NewGuid(),
                    CategoryId = category.Id,
                    IsWinner = nominationSeed.IsWinner,
                    Status = nominationSeed.Status,
                    Note = nominationSeed.Note
                };
                dbContext.Nominations.Add(nomination);

                var sortOrder = 0;
                Guid? firstPersonId = null;
                Guid? firstWorkId = null;

                foreach (var participantSeed in nominationSeed.Participants)
                {
                    Person? person = null;
                    Work? work = null;

                    if (participantSeed.Person is not null)
                    {
                        person = new Person
                        {
                            Id = Guid.NewGuid(),
                            Name = participantSeed.Person.Name,
                            Type = participantSeed.Person.Type
                        };
                        dbContext.People.Add(person);
                        firstPersonId ??= person.Id;
                    }

                    if (participantSeed.Work is not null)
                    {
                        work = new Work
                        {
                            Id = Guid.NewGuid(),
                            Type = participantSeed.Work.Type,
                            Title = participantSeed.Work.Title,
                            Year = participantSeed.Work.Year,
                            OriginalTitle = participantSeed.Work.OriginalTitle,
                            ShortDescription = participantSeed.Work.ShortDescription
                        };
                        dbContext.Works.Add(work);
                        firstWorkId ??= work.Id;
                    }

                    dbContext.NominationParticipants.Add(new NominationParticipant
                    {
                        Id = Guid.NewGuid(),
                        NominationId = nomination.Id,
                        PersonId = person?.Id,
                        WorkId = work?.Id,
                        Role = participantSeed.Role,
                        SortOrder = sortOrder++
                    });
                }

                AddExternalLinks(nominationSeed.ExternalLinks, nomination.Id, firstPersonId, firstWorkId);
            }
        }

        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
        await dbContext.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }

    private void AddExternalLinks(IEnumerable<ExternalLinkSeed>? links, Guid nominationId, Guid? personId, Guid? workId)
    {
        if (links is null) return;

        foreach (var link in links)
        {
            var entityId = link.EntityType.ToLowerInvariant() switch
            {
                "nomination" => nominationId,
                "person" => personId ?? nominationId,
                "work" => workId ?? nominationId,
                _ => nominationId
            };

            dbContext.ExternalLinks.Add(new ExternalLink
            {
                Id = Guid.NewGuid(),
                EntityType = link.EntityType,
                EntityId = entityId,
                Source = link.Source,
                ExternalId = link.ExternalId,
                Url = link.Url
            });
        }
    }

    private sealed record SeedDocument(CeremonySeed Ceremony, EditionSeed Edition, List<CategorySeed> Categories);
    private sealed record CeremonySeed(string Name, string Slug, string? Domain, string? Venue, string? OfficialSite);
    private sealed record EditionSeed(int Year, DateTimeOffset StartsAt, string Status);
    private sealed record CategorySeed(string Name, string ExpectedNomineeType, int SortOrder, List<NominationSeed> Nominations);
    private sealed record NominationSeed(bool IsWinner, string Status, string? Note, List<ParticipantSeed> Participants, List<ExternalLinkSeed>? ExternalLinks);
    private sealed record ParticipantSeed(string Role, PersonSeed? Person, WorkSeed? Work);
    private sealed record PersonSeed(string Name, string Type);
    private sealed record WorkSeed(string Type, string Title, int? Year, string? OriginalTitle, string? ShortDescription);
    private sealed record ExternalLinkSeed(string EntityType, string Source, string ExternalId, string Url);
}