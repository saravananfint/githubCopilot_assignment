import { test, expect } from '@playwright/test';

test('Add-to-basket flow updates the basket and shows the added item', async ({ page }) => {
  await page.goto('/');

  await page.getByRole('button', { name: /\[ ADD TO BASKET \]/i }).first().click();
  await page.getByRole('link', { name: 'Basket' }).click();

  await expect(page.getByText('Basket')).toBeVisible();
  await expect(page.getByText('.NET Bot Black Sweatshirt')).toBeVisible();
});
