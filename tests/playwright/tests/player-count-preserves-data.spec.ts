import { test, expect } from '@playwright/test';
import { waitForApp, clickPlus } from './_helpers';

test('data of a hidden player is restored when player count is raised again', async ({ page }) => {
  await page.goto('/');
  await waitForApp(page);

  // Switch to 4 players
  await page.getByTestId('switch-4').click();
  await expect(page.getByTestId('player-card-3')).toBeVisible();

  // Edit player 4's name (index 3) and accumulate some VP
  await page.getByTestId('player-name-3').fill('Test-Held');
  await page.getByTestId('player-name-3').press('Tab');

  await clickPlus(page, 'vpchips-3', 3);
  await expect(page.getByTestId('player-vp-3')).toHaveText('3');

  // Reduce to 2 — player 4 disappears
  await page.getByTestId('switch-2').click();
  await expect(page.getByTestId('player-card-3')).not.toBeVisible();

  // Raise back to 4 — player 4 should be restored
  await page.getByTestId('switch-4').click();
  await expect(page.getByTestId('player-card-3')).toBeVisible();

  await expect(page.getByTestId('player-name-3')).toHaveValue('Test-Held');
  await expect(page.getByTestId('player-vp-3')).toHaveText('3');
});
