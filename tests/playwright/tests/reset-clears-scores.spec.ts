import { test, expect } from '@playwright/test';
import { waitForApp, clickPlus } from './_helpers';

test('reset clears VP but preserves player name', async ({ page }) => {
  await page.goto('/');
  await waitForApp(page);

  // Accumulate some VP for player 0
  await clickPlus(page, 'worldvp-0', 3);
  await expect(page.getByTestId('player-vp-0')).toHaveText('3');

  // Edit player 0 name to "Alice"
  const nameInput = page.locator('[data-testid="player-card-0"] input.player-name');
  await nameInput.fill('Alice');
  await nameInput.press('Tab'); // trigger onchange

  // Click reset button
  await page.getByTestId('reset-btn').click();

  // Confirm reset in modal
  await page.getByTestId('reset-confirm').click();

  // VP should be reset to 0
  await expect(page.getByTestId('player-vp-0')).toHaveText('0');

  // Name should still be "Alice"
  await expect(nameInput).toHaveValue('Alice');
});
