import { test, expect } from '@playwright/test';
import { waitForApp, clickPlus } from './_helpers';

test('lead badge moves to player with higher VP', async ({ page }) => {
  await page.goto('/');
  await waitForApp(page);

  // Give player 0 one VP
  await clickPlus(page, 'worldvp-0', 1);
  // Give player 1 two VP (more than player 0)
  await clickPlus(page, 'worldvp-1', 2);

  // Player 1 should be leading
  await expect(page.getByTestId('lead-badge-1')).toHaveCSS('opacity', '1');
  // Player 0 should not be leading
  await expect(page.getByTestId('lead-badge-0')).toHaveCSS('opacity', '0');
});
