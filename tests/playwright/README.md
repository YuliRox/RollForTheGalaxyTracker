# RFTG Playwright Tests

## Setup

```powershell
cd tests/playwright
npm install
npx playwright install chromium
```

## Running Tests via Aspire Dashboard (recommended)

The Playwright project is registered in the AppHost as a resource named `playwright` with `WithExplicitStart()`, so it will not run automatically when the AppHost starts.

1. Start the AppHost:
   ```powershell
   dotnet run --project src/RFTG.AppHost
   ```

2. Open the Aspire dashboard (URL printed on startup).

3. Find the `playwright` resource and click **Start**. Aspire will inject the `webfrontend` URL automatically via service-discovery environment variables — no manual URL configuration required.

4. To run the tests again, click **Restart** (or **Stop** then **Start**) on the `playwright` resource in the dashboard.

## Running Tests Manually

If you want to run tests outside of Aspire:

1. Start the AppHost as above and note the `webfrontend` URL from the dashboard.

2. Set the URL and run:
   ```powershell
   $env:RFTG_WEB_URL="https://localhost:5443"; npx playwright test
   ```

   Or with interactive UI:
   ```powershell
   $env:RFTG_WEB_URL="https://localhost:5443"; npx playwright test --ui
   ```

If neither Aspire env vars nor `RFTG_WEB_URL` are set, the tests default to `https://localhost:5001`.

## URL Resolution Order

`playwright.config.ts` resolves the base URL in this order:

1. `services__webfrontend__https__0` (injected by Aspire via `WithReference`)
2. `services__webfrontend__http__0` (injected by Aspire via `WithReference`)
3. `RFTG_WEB_URL` (manual override)
4. `https://localhost:5001` (hard-coded fallback)
