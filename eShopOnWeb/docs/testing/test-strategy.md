# Test strategy

## Test scope

Use tests at the level that matches the risk and the user-visible behavior:

- Unit tests for domain logic, entities, specifications, and small services in `tests/UnitTests`.
- Integration tests for data access and persistence behavior in `tests/IntegrationTests`.
- Functional tests for web endpoints and page-level behavior in `tests/FunctionalTests`.
- Public API tests for contract and authorization behavior in `tests/PublicApiIntegrationTests`.
- End-to-end browser tests for critical user journeys in `tests/EndToEndTests`.

## Test types

Keep the suite layered so the fastest tests catch most regressions and the browser tests focus on the highest-value flows.

- Prefer deterministic, fast unit and integration tests for business rules.
- Use functional and API tests to cover controller, endpoint, and auth behavior.
- Reserve Playwright for smoke and critical journeys such as catalog browsing and basket flow.

## AI usage guidelines

When generating or refactoring tests with AI:

- Preserve the user intent and avoid over-testing implementation details.
- Prefer semantic locators such as `GetByRole`, `GetByText`, and `GetByTestId` for UI tests.
- Keep assertions tied to observable outcomes rather than internal state.
- Refactor generated tests for readability and maintainability before relying on them.

## Risk areas

Pay special attention to the areas that are most likely to regress or affect user trust:

- Basket and checkout flow
- Authentication and authorization
- Catalog listing and filtering
- Public API contracts and role-based access
- Browser-driven flows that depend on seeded data and local environment setup
