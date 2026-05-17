import { test, expect } from '@playwright/test';
import { waitForApp, clickSwatch } from './_helpers';

test('exactly 5 swatches render for player 0 and active marker moves on click', async ({ page }) => {
  await page.goto('/');
  await waitForApp(page);

  // Locate all swatch buttons for player 0
  const swatches = page.locator('[data-testid^="swatch-0-"]');
  await expect(swatches).toHaveCount(5);

  // Click each swatch and verify the active marker follows it
  for (let i = 0; i < 5; i++) {
    await clickSwatch(page, 0, i);

    // The clicked swatch should have data-active="true"
    await expect(page.getByTestId(`swatch-0-${i}`)).toHaveAttribute('data-active', 'true');

    // All other swatches for player 0 should have data-active="false"
    for (let j = 0; j < 5; j++) {
      if (j !== i) {
        await expect(page.getByTestId(`swatch-0-${j}`)).toHaveAttribute('data-active', 'false');
      }
    }
  }
});
