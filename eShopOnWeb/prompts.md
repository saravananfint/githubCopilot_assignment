Task 1:
	@workspace Create a new file docs/testing/setup-notes.md. Analyze the repository and document the required .NET SDK version, restore/build/test commands, application run steps, and any common setup issues for new developers.

Task 2:
	@workspace Create a new file .github/copilot-instructions.md for this repository.

	Include:
	- Testing standards
	- Test naming conventions
	- Playwright locator best practices
	- Code review guidelines

	Keep the instructions concise, practical, and repository-wide.

Task 3:
	@workspace Create docs/testing/test-strategy.md for this repository.

	Include:
	- Test scope
	- Test types
	- AI usage guidelines
	- Risk areas

	Keep it concise and aligned with the existing project structure and testing approach.

Task 4:
	@workspace Review the solution and create at least two xUnit tests each for the Basket, Order, and Catalog modules. Follow the existing test project structure, naming conventions, and xUnit patterns used in the repository. Place the tests in the appropriate test project and ensure they are deterministic, readable, and cover the core business logic.

Task 5:
	@workspace Analyze the repository and create one integration test for the Home page, Catalog page, or an existing API endpoint using the project's current integration testing approach. Follow the existing test project structure, fixtures, naming conventions, and assertions.

Task 6:
	@workspace Analyze the repository and create the following Playwright end-to-end tests using the existing Playwright project structure, configuration, and test patterns.

	1. Create tests/e2e/catalog.spec.ts
	   - Verify the Catalog page loads successfully.
	   - Confirm the product list is displayed.

	2. Create tests/e2e/basket.spec.ts
	   - Verify the add-to-basket flow.
	   - Add a product to the basket.
	   - Confirm the basket is updated.
	   - Verify the added item is visible in the basket.

	Follow the repository's existing Playwright configuration, page objects (if available), locator strategy, fixtures, naming conventions, and assertions. Reuse existing helpers and avoid introducing a new test structure.

Task 7:
	@workspace Create docs/testing/test-data.md for this repository.

	Include valid and invalid test data for:
		- Products
		- Basket
		- Orders

	Follow the existing domain model and repository conventions. Organize the data into positive and negative test scenarios using clear Markdown tables.

Task 8:
	@workspace Analyze the repository and create docs/testing/defect-analysis.md documenting one potential defect or testing risk identified during testing.

	Include:
	- Title
	- Description
	- Steps to reproduce (if applicable)
	- Expected result
	- Actual result or observed risk
	- Impact
	- Severity and priority
	- Recommended fix

	Base the analysis on the application's existing functionality and testing observations, and format the document using Markdown.
	
Task 9:
	@workspace Create docs/testing/copilot-review-checklist.md as a pre-submission checklist for this repository.

	Include checks for:
	- Required documentation is complete
	- Unit tests are added and passing
	- Integration tests are added and passing
	- Playwright E2E tests are added and passing
	- Test data documentation is complete
	- Defect analysis is documented
	- Coding standards and repository conventions are followed
	- No build or test failures
	- No unnecessary files or changes are included

	Format the checklist using Markdown checkboxes.
	
Task 10:
	@workspace Analyze the repository and create README-AI-TESTING-SUBMISSION.md summarizing the completed assessment.

	Include:
	- Overview of the work completed
	- Documentation created
	- Unit, integration, and Playwright tests added
	- Test execution results and what passed
	- Files created and modified
	- Changes made after GitHub Copilot generation (review, corrections, refinements, or improvements)
	- Assumptions, limitations, and any known issues

	Format the document using clear Markdown headings and tables where appropriate.