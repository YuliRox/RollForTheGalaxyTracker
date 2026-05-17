import { test, expect } from '@playwright/test';
import { waitForApp, clickPlus } from './_helpers';

test('/display reflects VP changes made on the home page without reloading', async ({ browser }) => {
  const baseURL = process.env.RFTG_WEB_URL ?? 'https://localhost:5001';

  const contextA = await browser.newContext();
  const contextB = await browser.newContext();

  const pageA = await contextA.newPage();
  const pageB = await contextB.newPage();

  // Page A: home page
  await pageA.goto(baseURL);
  await waitForApp(pageA);

  // Page B: display page
  await pageB.goto(baseURL + '/display');
  await waitForApp(pageB);

  // Ensure both start from the same VP state — reset first
  await pageA.getByTestId('reset-btn').click();
  await pageA.getByTestId('reset-confirm').click();

  // Add 1 VP-chip for player 0 on page A
  await clickPlus(pageA, 'vpchips-0', 1);

  // /display should reflect this within 3 seconds without manual reload.
  // Player 0 now leads with 1 VP, so they appear first (sorted position 0).
  await expect(pageB.getByTestId('display-player-vp-0')).toHaveText('1', { timeout: 3000 });

  await contextA.close();
  await contextB.close();
});
