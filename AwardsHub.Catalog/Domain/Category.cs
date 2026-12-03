namespace AwardsHub.Catalog.Domain;

public sealed class Category
{
    public Guid Id { get; set; }
    public Guid EditionId { get; set; }
    public required string Name { get; set; }
    public required string ExpectedNomineeType { get; set; }
    public int SortOrder { get; set; }
    public Guid? CanonicalCategoryId { get; set; }

    public Edition? Edition { get; set; }
    public ICollection<Nomination> Nominations { get; set; } = [];
}