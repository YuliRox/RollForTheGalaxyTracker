# RFTG Playwright Tests

## Setup

```powershell
cd tests/playwright
npm install
npx playwright install chromium
```

## Running Tests

1. Start the AppHost:
   ```powershell
   dotnet run --project src/RFTG.AppHost
   ```

2. Discover the `webfrontend` URL from the Aspire dashboard (printed on startup), or use the `aspire` skill to inspect running resources.

3. Run the tests with the discovered URL:
   ```powershell
   $env:RFTG_WEB_URL="https://localhost:XXXX"; npx playwright test
   ```

   Or with interactive UI:
   ```powershell
   $env:RFTG_WEB_URL="https://localhost:XXXX"; npx playwright test --ui
   ```

If `RFTG_WEB_URL` is not set, the tests default to `https://localhost:5001`.
