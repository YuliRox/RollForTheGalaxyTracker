import { test, expect } from '@playwright/test';
import { waitForApp, clickPlus } from './_helpers';

// With 2 players the pool is 30 chips.
// normal:   remaining > 12  (> 40 % of 30)
// warning:  remaining 7–12  (> 20 % and <= 40 %)
// critical: remaining <= 6  (<= 20 % of 30)
test('vp-pool-remaining CSS class transitions through normal → warning → critical', async ({ page }) => {
  await page.goto('/');
  await waitForApp(page);

  // Ensure 2 players (default)
  await page.getByTestId('switch-2').click();

  const poolEl = page.getByTestId('vp-pool-remaining');

  // Initially 0 chips used — should be normal
  await expect(poolEl).toHaveClass(/normal/);

  // Use 18 chips on player 0 → 12 remaining (40 % = boundary, still normal)
  await clickPlus(page, 'vpchips-0', 18);
  await expect(poolEl).toHaveClass(/normal/);

  // Use 1 more → 11 remaining (< 40 %) → warning
  await clickPlus(page, 'vpchips-0', 1);
  await expect(poolEl).toHaveClass(/warning/);

  // Use 5 more → 6 remaining (<= 20 %) → critical
  await clickPlus(page, 'vpchips-0', 5);
  await expect(poolEl).toHaveClass(/critical/);
});
