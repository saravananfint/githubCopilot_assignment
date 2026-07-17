using Microsoft.eShopWeb.ApplicationCore.Entities.BasketAggregate;
using Xunit;

namespace Microsoft.eShopWeb.UnitTests.ApplicationCore.Entities.BasketTests;

public class BasketSetNewBuyerId
{
    private readonly string _buyerId = "Test buyerId";
    private readonly string _newBuyerId = "New buyerId";

    [Fact]
    public void UpdatesBuyerIdWhenNewBuyerIdIsSet()
    {
        var basket = new Basket(_buyerId);
        basket.SetNewBuyerId(_newBuyerId);

        Assert.Equal(_newBuyerId, basket.BuyerId);
    }

    [Fact]
    public void PreservesExistingItemsWhenBuyerIdIsChanged()
    {
        var basket = new Basket(_buyerId);
        basket.AddItem(123, 1.23m, 2);
        basket.SetNewBuyerId(_newBuyerId);

        Assert.Equal(1, basket.Items.Count);
        Assert.Equal(2, basket.TotalItems);
        Assert.Equal(_newBuyerId, basket.BuyerId);
    }
}
