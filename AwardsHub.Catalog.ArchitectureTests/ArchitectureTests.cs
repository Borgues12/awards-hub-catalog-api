using AwardsHub.Catalog.Persistence;
using NetArchTest.Rules;

namespace AwardsHub.Catalog.ArchitectureTests;

public class ArchitectureTests
{
    [Fact]
    public void Catalog_and_Contracts_should_not_depend_on_AspNetCore()
    {
        var assemblies = new[]
        {
            typeof(CatalogDbContext).Assembly,
            typeof(AwardsHub.Catalog.Contracts.AssemblyMarker).Assembly
        };

        foreach (var assembly in assemblies)
        {
            var result = Types.InAssembly(assembly)
                .ShouldNot()
                .HaveDependencyOn("Microsoft.AspNetCore")
                .GetResult();

            Assert.True(result.IsSuccessful, FormatFailures(assembly.GetName().Name ?? assembly.FullName ?? "unknown", result));
        }
    }

    [Fact]
    public void Contracts_should_not_depend_on_Catalog()
    {
        var references = typeof(AwardsHub.Catalog.Contracts.AssemblyMarker).Assembly
            .GetReferencedAssemblies()
            .Select(a => a.Name)
            .ToList();

        Assert.DoesNotContain("AwardsHub.Catalog", references);
    }

    [Fact]
    public void Dapper_usage_should_be_confined_to_Features_query_classes()
    {
        var result = Types.InAssembly(typeof(CatalogDbContext).Assembly)
            .That()
            .HaveDependencyOn("Dapper")
            .Should()
            .ResideInNamespaceContaining(".Features.")
            .GetResult();

        Assert.True(result.IsSuccessful, FormatFailures("AwardsHub.Catalog Dapper usage", result));
    }

    private static string FormatFailures(string scope, TestResult result)
    {
        var failingTypes = result.FailingTypes ?? [];
        return $"{scope}: {string.Join(", ", failingTypes.Select(t => t.FullName))}";
    }
}