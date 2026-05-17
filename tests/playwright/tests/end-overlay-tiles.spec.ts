import { test, expect } from '@playwright/test';
import { waitForApp, clickPlus } from './_helpers';

test('end-of-game overlay appears when a player reaches 15 tiles', async ({ page }) => {
  await page.goto('/');
  await waitForApp(page);

  // Set world count to 10 and dev count to 5 for player 0 (total = 15)
  await clickPlus(page, 'worldcount-0', 10);
  await clickPlus(page, 'devcount-0', 5);

  await expect(page.getByTestId('end-overlay')).toBeVisible();
});
