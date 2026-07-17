using static Microsoft.Playwright.Assertions;
using Microsoft.Playwright;
using Xunit;

namespace Microsoft.eShopWeb.EndToEndTests.Playwright;

public sealed class BasketFlowTests(BrowserFixture browserFixture) : IClassFixture<BrowserFixture>
{
    [Fact]
    public async Task Basket_AddingItem_UpdatesBasketAndShowsItem()
    {
        await using IBrowserContext context = await browserFixture.Browser.NewContextAsync(new BrowserNewContextOptions
        {
            IgnoreHTTPSErrors = true
        });
        IPage page = await context.NewPageAsync();

        await page.GotoAsync(browserFixture.BaseUrl);
        await page.GetByRole(AriaRole.Button, new() { Name = "[ ADD TO BASKET ]" }).First.ClickAsync();
        await page.GetByRole(AriaRole.Link, new() { Name = "Basket" }).ClickAsync();

        await Expect(page.GetByText(".NET Bot Black Sweatshirt")).ToBeVisibleAsync();
        await Expect(page.GetByText("Basket" )).ToBeVisibleAsync();
    }
}
