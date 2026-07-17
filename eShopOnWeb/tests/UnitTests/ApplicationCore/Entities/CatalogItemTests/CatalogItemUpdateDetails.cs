using Microsoft.eShopWeb.ApplicationCore.Entities;
using Xunit;

namespace Microsoft.eShopWeb.UnitTests.ApplicationCore.Entities.CatalogItemTests;

public class CatalogItemUpdateDetails
{
    [Fact]
    public void UpdatesNameDescriptionAndPriceWhenDetailsAreValid()
    {
        var catalogItem = new CatalogItem(1, 2, "Old description", "Old name", 10m, "old.jpg");
        var details = new CatalogItem.CatalogItemDetails("New name", "New description", 25m);

        catalogItem.UpdateDetails(details);

        Assert.Equal("New name", catalogItem.Name);
        Assert.Equal("New description", catalogItem.Description);
        Assert.Equal(25m, catalogItem.Price);
    }

    [Fact]
    public void ThrowsArgumentExceptionWhenPriceIsNotPositive()
    {
        var catalogItem = new CatalogItem(1, 2, "Description", "Name", 10m, "test.jpg");
        var details = new CatalogItem.CatalogItemDetails("Updated name", "Updated description", 0m);

        Assert.Throws<ArgumentException>(() => catalogItem.UpdateDetails(details));
    }
}
