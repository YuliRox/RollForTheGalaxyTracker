import { test, expect } from '@playwright/test';
import { waitForApp } from './_helpers';

test('switching to 3 players shows player-card-2 with default name "Spieler 3"', async ({ page }) => {
  await page.goto('/');
  await waitForApp(page);

  // Default is 2 players — card-2 should not exist yet
  await expect(page.getByTestId('player-card-2')).not.toBeVisible();

  // Switch to 3 players
  await page.getByTestId('switch-3').click();

  // Third card should now be visible
  await expect(page.getByTestId('player-card-2')).toBeVisible();

  // Default name for the third player slot is "Spieler 3"
  await expect(page.getByTestId('player-name-2')).toHaveValue('Spieler 3');
});
