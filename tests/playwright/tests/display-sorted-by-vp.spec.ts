import { test, expect } from '@playwright/test';
import { waitForApp, clickPlus, navigate } from './_helpers';

test('/display shows the player with more VP in the first position', async ({ page }) => {
  await page.goto('/');
  await waitForApp(page);

  // Give player 0 a recognisable name and 2 VP-chips
  await page.getByTestId('player-name-0').fill('Wenig-VP');
  await page.getByTestId('player-name-0').press('Tab');
  await clickPlus(page, 'vpchips-0', 2);

  // Give player 1 more VP-chips (7)
  await page.getByTestId('player-name-1').fill('Viel-VP');
  await page.getByTestId('player-name-1').press('Tab');
  await clickPlus(page, 'vpchips-1', 7);

  // Navigate to /display
  await navigate(page, '/display');

  // The first card (sorted position 0) should show the player with more VP
  await expect(page.getByTestId('display-player-name-0')).toHaveText('Viel-VP');
  await expect(page.getByTestId('display-player-vp-0')).toHaveText('7');
});
