using Xunit;

namespace Microsoft.eShopWeb.FunctionalTests.Web.Pages;

[Collection("Sequential")]
public class CatalogPageDisplaysProducts(TestApplication factory) : IClassFixture<TestApplication>
{
    public HttpClient Client { get; } = factory.CreateClient();

    [Fact]
    public async Task ReturnsCatalogPageWithProductDetails()
    {
        // Arrange & Act
        var response = await Client.GetAsync("/catalog", TestContext.Current.CancellationToken);
        response.EnsureSuccessStatusCode();
        var stringResponse = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        // Assert
        Assert.Contains("Catalog", stringResponse);
        Assert.Contains(".NET Bot Black Sweatshirt", stringResponse);
        Assert.Contains("Add to cart", stringResponse);
    }
}
