import { defineConfig } from '@playwright/test';

export default defineConfig({
  testDir: './tests/e2e',
  use: {
    baseURL: 'https://localhost:5001',
    ignoreHTTPSErrors: true,
  },
});
