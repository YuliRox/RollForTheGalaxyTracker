import { test, expect } from '@playwright/test';
import { waitForApp, clickPlus } from './_helpers';

test('clicking worldvp-0-plus 5 times shows 5 total VP for player 0', async ({ page }) => {
  await page.goto('/');
  await waitForApp(page);

  await clickPlus(page, 'worldvp-0', 5);

  await expect(page.getByTestId('player-vp-0')).toHaveText('5');
});
