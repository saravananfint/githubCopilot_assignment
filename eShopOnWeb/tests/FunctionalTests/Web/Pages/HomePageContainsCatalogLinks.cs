using Xunit;

namespace Microsoft.eShopWeb.FunctionalTests.Web.Pages;

[Collection("Sequential")]
public class HomePageContainsCatalogLinks(TestApplication factory) : IClassFixture<TestApplication>
{
    public HttpClient Client { get; } = factory.CreateClient();

    [Fact]
    public async Task ReturnsHomePageWithCatalogNavigationLinks()
    {
        // Arrange & Act
        var response = await Client.GetAsync("/", TestContext.Current.CancellationToken);
        response.EnsureSuccessStatusCode();
        var stringResponse = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        // Assert
        Assert.Contains("/catalog", stringResponse);
        Assert.Contains(".NET Bot Black Sweatshirt", stringResponse);
    }
}
