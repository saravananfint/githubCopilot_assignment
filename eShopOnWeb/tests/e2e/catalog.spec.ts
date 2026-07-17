import { test, expect } from '@playwright/test';

test('Catalog page loads successfully and shows the product list', async ({ page }) => {
  await page.goto('/');

  await expect(page).toHaveTitle(/Catalog - Microsoft\.eShopOnWeb/i);
  await expect(page.getByRole('button', { name: /\[ ADD TO BASKET \]/i }).first()).toBeVisible();
  await expect(page.getByText('.NET Bot Black Sweatshirt')).toBeVisible();
});
