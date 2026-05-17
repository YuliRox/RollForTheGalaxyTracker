import { defineConfig, devices } from '@playwright/test';

// Aspire injects service-discovery env vars when this project is started from the AppHost.
// Priority: Aspire https → Aspire http → legacy RFTG_WEB_URL → local dev default.
const aspireHttpsUrl = process.env['services__webfrontend__https__0'];
const aspireHttpUrl = process.env['services__webfrontend__http__0'];
const baseURL = aspireHttpsUrl ?? aspireHttpUrl ?? process.env.RFTG_WEB_URL ?? 'https://localhost:5001';

export default defineConfig({
  testDir: './tests',
  retries: 0,
  use: {
    baseURL,
    headless: true,
    screenshot: 'only-on-failure',
    trace: 'on-first-retry',
  },
  projects: [
    {
      name: 'chromium',
      use: { ...devices['Desktop Chrome'] },
    },
  ],
});
