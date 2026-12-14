namespace SystemSim.Core.Model;

/// <summary>One sidebar section, e.g. "Data" with Cache, SQL Database, ...</summary>
public sealed record CatalogGroup(ComponentCategory Category, IReadOnlyList<CatalogEntry> Entries)
{
    public string Title => Category.ToString();
}
