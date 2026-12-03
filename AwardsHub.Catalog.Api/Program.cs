using AwardsHub.Catalog.Api.Features.Ceremonies;
using AwardsHub.Catalog.Api.Features.Editions;
using AwardsHub.Catalog.Features.Ceremonies.ListCeremonies;
using AwardsHub.Catalog.Features.Editions.GetEditionNominations;
using AwardsHub.Catalog.Features.Editions.ListEditions;
using AwardsHub.Catalog.Persistence;
using AwardsHub.Catalog.Persistence.Seed;
using Microsoft.EntityFrameworkCore;
using Npgsql;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddDbContext<CatalogDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("Catalog"),
        npgsql => npgsql.MigrationsHistoryTable("__EFMigrationsHistory", "catalog")));
builder.Services.AddSingleton(_ => NpgsqlDataSource.Create(builder.Configuration.GetConnectionString("Catalog")!));
builder.Services.AddScoped<ListCeremoniesQuery>();
builder.Services.AddScoped<ListEditionsQuery>();
builder.Services.AddScoped<GetEditionNominationsQuery>();

var app = builder.Build();

if (args.Contains("--seed", StringComparer.OrdinalIgnoreCase))
{
    using var scope = app.Services.CreateScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();
    var seeder = new CatalogSeeder(dbContext);
    var seedPath = Path.Combine(AppContext.BaseDirectory, "Seed", "oscars-96-example.json");
    await seeder.SeedFromFileAsync(seedPath);

    Console.WriteLine("Seed completed. Table counts:");
    Console.WriteLine($"  ceremony: {await dbContext.Ceremonies.CountAsync()}");
    Console.WriteLine($"  edition: {await dbContext.Editions.CountAsync()}");
    Console.WriteLine($"  category: {await dbContext.Categories.CountAsync()}");
    Console.WriteLine($"  nomination: {await dbContext.Nominations.CountAsync()}");
    Console.WriteLine($"  nomination_participant: {await dbContext.NominationParticipants.CountAsync()}");
    Console.WriteLine($"  work: {await dbContext.Works.CountAsync()}");
    Console.WriteLine($"  person: {await dbContext.People.CountAsync()}");
    Console.WriteLine($"  external_link: {await dbContext.ExternalLinks.CountAsync()}");
    return;
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapListCeremonies();
app.MapListEditions();
app.MapGetEditionNominations();

app.Run();

public partial class Program;
