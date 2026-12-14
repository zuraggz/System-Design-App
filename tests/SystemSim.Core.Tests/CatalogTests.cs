using SystemSim.Core.Model;

namespace SystemSim.Core.Tests;

public class CatalogTests
{
    [Fact]
    public void Every_component_type_has_exactly_one_entry()
    {
        foreach (var type in Enum.GetValues<ComponentType>())
        {
            Assert.Single(Catalog.All, entry => entry.Type == type);
        }
    }

    [Fact]
    public void Labels_are_unique()
    {
        var labels = Catalog.All.Select(entry => entry.Label).ToList();

        Assert.Equal(labels.Count, labels.Distinct().Count());
    }

    [Fact]
    public void Groups_contain_every_entry_in_category_order()
    {
        Assert.Equal(Enum.GetValues<ComponentCategory>(), Catalog.Groups.Select(group => group.Category));
        Assert.Equal(Catalog.All.Count, Catalog.Groups.Sum(group => group.Entries.Count));
    }

    [Fact]
    public void First_component_of_a_type_gets_the_plain_label()
    {
        Assert.Equal("Server", Catalog.NewComponentName(ComponentType.Server, []));
    }

    [Fact]
    public void Next_components_of_the_same_type_get_numbers()
    {
        Assert.Equal("Server 2", Catalog.NewComponentName(ComponentType.Server, ["Server"]));
        Assert.Equal("Server 3", Catalog.NewComponentName(ComponentType.Server, ["Server", "Server 2"]));
    }

    [Fact]
    public void A_freed_number_is_reused()
    {
        Assert.Equal("Server 2", Catalog.NewComponentName(ComponentType.Server, ["Server", "Server 3"]));
    }

    [Fact]
    public void Names_of_other_types_are_ignored()
    {
        Assert.Equal("Cache", Catalog.NewComponentName(ComponentType.Cache, ["Server", "Server 2"]));
    }
}
