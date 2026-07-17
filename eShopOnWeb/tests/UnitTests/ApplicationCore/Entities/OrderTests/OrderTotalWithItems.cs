using Microsoft.eShopWeb.ApplicationCore.Entities.OrderAggregate;
using Microsoft.eShopWeb.UnitTests.Builders;
using Xunit;

namespace Microsoft.eShopWeb.UnitTests.ApplicationCore.Entities.OrderTests;

public class OrderTotalWithItems
{
    [Fact]
    public void SumsMultipleItemsWhenCalculatingTotal()
    {
        var builder = new OrderBuilder();
        var items = new List<OrderItem>
        {
            new(builder.TestCatalogItemOrdered, 10m, 2),
            new(builder.TestCatalogItemOrdered, 5m, 3)
        };

        var order = builder.WithItems(items);

        Assert.Equal(35m, order.Total());
    }

    [Fact]
    public void ReturnsZeroForOrderWithNoItems()
    {
        var order = new OrderBuilder().WithNoItems();

        Assert.Equal(0m, order.Total());
    }
}
