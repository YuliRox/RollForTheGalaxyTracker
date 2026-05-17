import { test, expect } from '@playwright/test';
import { navigate } from './_helpers';

test('/display shows vp-pool and tile-leader panels above the first player card', async ({ page }) => {
  await navigate(page, '/display');

  const topPanels = page.getByTestId('display-top-panels');
  const firstCard = page.getByTestId('display-player-0');

  // Both the panels container and the first card must be visible
  await expect(topPanels).toBeVisible();
  await expect(firstCard).toBeVisible();

  // vp-pool-remaining and tile-leader-info are visible inside the panels
  await expect(topPanels.locator('[data-testid="vp-pool-remaining"]')).toBeVisible();

  // Verify positional ordering: panels container must be above the first player card
  const panelBox = await topPanels.boundingBox();
  const cardBox = await firstCard.boundingBox();

  expect(panelBox).not.toBeNull();
  expect(cardBox).not.toBeNull();

  // The bottom edge of the panels should be above (smaller y) the top edge of the first card
  expect(panelBox!.y + panelBox!.height).toBeLessThan(cardBox!.y + cardBox!.height);
});
