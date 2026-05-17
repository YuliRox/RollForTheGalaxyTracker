import { test, expect, chromium } from '@playwright/test';
import { waitForApp, clickPlus } from './_helpers';

test('VP change in one browser context is reflected in another without refresh', async ({ browser }) => {
  const contextA = await browser.newContext();
  const contextB = await browser.newContext();

  const pageA = await contextA.newPage();
  const pageB = await contextB.newPage();

  const baseURL = process.env.RFTG_WEB_URL ?? 'https://localhost:5001';

  await pageA.goto(baseURL);
  await waitForApp(pageA);

  await pageB.goto(baseURL);
  await waitForApp(pageB);

  // Click vpchips-0-plus in page A
  await clickPlus(pageA, 'vpchips-0', 1);

  // Page B should reflect the change within 2 seconds (no reload)
  await expect(pageB.getByTestId('player-vp-0')).toHaveText('1', { timeout: 2000 });

  await contextA.close();
  await contextB.close();
});
