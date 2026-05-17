import { test, expect } from '@playwright/test';
import { waitForApp } from './_helpers';

test('player name is persisted after editing and reloading the page', async ({ page }) => {
  await page.goto('/');
  await waitForApp(page);

  const nameInput = page.getByTestId('player-name-0');

  // Clear current value and type a new name, then commit with Tab
  await nameInput.fill('Galaxis-König');
  await nameInput.press('Tab');

  // Reload and assert the name survived (server-side state)
  await page.reload();
  await waitForApp(page);

  await expect(page.getByTestId('player-name-0')).toHaveValue('Galaxis-König');
});
