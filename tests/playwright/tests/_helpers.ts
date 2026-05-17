import { Page, expect } from '@playwright/test';

/**
 * Wait for the Blazor circuit to attach by asserting the h1 is visible.
 */
export async function waitForApp(page: Page): Promise<void> {
  await expect(page.locator('h1')).toBeVisible();
}

/**
 * Navigate to a path relative to the base URL.
 */
export async function navigate(page: Page, path: string): Promise<void> {
  const base = process.env.RFTG_WEB_URL ?? 'https://localhost:5001';
  await page.goto(base + path);
  await waitForApp(page);
}

/**
 * Click the swatch button for a given player index and color index (0–4).
 */
export async function clickSwatch(page: Page, playerIdx: number, colorIdx: number): Promise<void> {
  await page.getByTestId(`swatch-${playerIdx}-${colorIdx}`).click();
}

/**
 * Click the plus button of a counter n times.
 */
export async function clickPlus(page: Page, testId: string, n = 1): Promise<void> {
  const btn = page.getByTestId(`${testId}-plus`);
  for (let i = 0; i < n; i++) {
    await btn.click();
  }
}

/**
 * Click the minus button of a counter n times.
 */
export async function clickMinus(page: Page, testId: string, n = 1): Promise<void> {
  const btn = page.getByTestId(`${testId}-minus`);
  for (let i = 0; i < n; i++) {
    await btn.click();
  }
}

/**
 * Get the text content of a data-testid element.
 */
export async function getValue(page: Page, testId: string): Promise<string> {
  return (await page.getByTestId(testId).textContent()) ?? '';
}
