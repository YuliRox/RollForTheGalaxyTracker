import { test, expect } from '@playwright/test';
import { waitForApp, clickPlus } from './_helpers';

test('end-of-game overlay appears when VP chip pool reaches 0', async ({ page }) => {
  await page.goto('/');
  await waitForApp(page);

  // With 2 players the pool is 30. Distribute all 30 chips: 15 each.
  await clickPlus(page, 'vpchips-0', 15);
  await clickPlus(page, 'vpchips-1', 15);

  await expect(page.getByTestId('end-overlay')).toBeVisible();
  await expect(page.getByTestId('vp-pool-remaining')).toHaveText('0');
});
