import { test, expect } from '@playwright/test';
import { waitForApp, clickPlus } from './_helpers';

test('tile-leader display updates when another player overtakes the current leader', async ({ page }) => {
  await page.goto('/');
  await waitForApp(page);

  // Give player 0 a name and 5 world tiles
  await page.getByTestId('player-name-0').fill('Alpha');
  await page.getByTestId('player-name-0').press('Tab');
  await clickPlus(page, 'worldcount-0', 5);

  // Tile leader should now show player 0
  await expect(page.getByTestId('tile-leader-info')).toContainText('Alpha');

  // Give player 1 a name and push to 8 world tiles — now leads
  await page.getByTestId('player-name-1').fill('Beta');
  await page.getByTestId('player-name-1').press('Tab');
  await clickPlus(page, 'worldcount-1', 8);

  // Tile leader should switch to player 1
  await expect(page.getByTestId('tile-leader-info')).toContainText('Beta');
  await expect(page.getByTestId('tile-leader-count')).toHaveText('8');
});
