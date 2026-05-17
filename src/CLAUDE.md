# CLAUDE.md

## Commands

```powershell
# Build all projects
dotnet build RFTG.sln

# Run tests
dotnet test RFTG.Tests

# Run a single test
dotnet test RFTG.Tests --filter "FullyQualifiedName~GetWebResourceRootReturnsOkStatusCode"
```

## Architecture

**`RFTG.AppHost`** — Aspire orchestration. Registers `webfrontend` (Blazor) and `apiservice` (API) as resources with service discovery wired between them.

**`RFTG.Web`** — Blazor Server frontend (.NET 10, Interactive Server rendering). Communicates with the API via a typed `HttpClient` named `"apiservice"` resolved through Aspire service discovery (`https+http://apiservice`).

**`RFTG.ApiService`** — ASP.NET Core minimal API backend. All RFTG game state endpoints will live here.

**`RFTG.ServiceDefaults`** — Shared extension methods applied to both Web and API: OpenTelemetry traces/metrics, health checks, resilience handlers, and service discovery configuration.

**`RFTG.Tests`** — xUnit v3 integration tests using `DistributedApplicationTestingBuilder` (Aspire.Hosting.Testing). Tests spin up the full AppHost in-process.

## Key Conventions

- All projects target `net10.0`.
- Service communication uses Aspire service discovery — never hardcode URLs between Web and ApiService. Register HTTP clients via `AddHttpClient` with the resource name as the base address scheme.
- The MCP server for Aspire is configured in `../.mcp.json` and `../.vscode/mcp.json` — use the `aspire` skill to interact with running resources, logs, and traces.
