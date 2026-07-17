# Copilot instructions for eShopOnWeb

## Testing standards
- Prefer small, deterministic tests that exercise real behavior over mock-heavy tests.
- Keep unit, integration, functional, and end-to-end tests in their existing project areas under tests/.
- Use the solution-level test command when validating broad changes: `dotnet test eShopOnWeb.slnx`.
- For UI changes, verify the relevant browser flow with Playwright and include artifacts only when they help diagnose a failure.

## Test naming conventions
- Use descriptive, intent-based names that read like a scenario: `Catalog_DisplaysSeededProducts`, `Basket_AddItem_ShowsUpdatedTotal`.
- Prefer `Given/When/Then` style when it improves readability, but keep names concise.
- Name the test after the behavior under test, not the implementation detail.

## Playwright locator best practices
- Prefer semantic locators such as `GetByRole`, `GetByText`, and `GetByTestId`.
- Avoid brittle CSS selectors and XPath unless the UI has no stable accessible hook.
- Keep assertions focused on user-visible outcomes rather than implementation details.
- Extract page helpers only when they meaningfully improve readability and reuse.

## Code review guidelines
- Favor clear intent, minimal change, and maintainability over cleverness.
- Keep new code consistent with the surrounding patterns in the repository.
- Call out security, performance, and accessibility concerns when relevant.
- Ensure tests are included for behavior changes and that they are reliable and localized.
