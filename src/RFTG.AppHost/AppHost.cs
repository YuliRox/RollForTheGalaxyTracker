var builder = DistributedApplication.CreateBuilder(args);

// apiservice is kept in the topology for future API-persistence integration (see doc/architecture.md)
var apiService = builder.AddProject<Projects.RFTG_ApiService>("apiservice")
    .WithHttpHealthCheck("/health")
    .WithExplicitStart();

var web = builder.AddProject<Projects.RFTG_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health");

// LAN endpoints bind fixed ports on 0.0.0.0 so the app is reachable on the local network.
// Only register them in run mode — during testing the AppHost is spun up in-process by
// DistributedApplicationTestingBuilder and the fixed ports would clash.
if (builder.ExecutionContext.IsRunMode)
{
    web.WithHttpEndpoint(port: 5080, name: "lan-http", isProxied: false)
       .WithHttpsEndpoint(port: 5443, name: "lan-https", isProxied: false)
       .WithEndpoint("lan-http", e => e.TargetHost = "0.0.0.0")
       .WithEndpoint("lan-https", e => e.TargetHost = "0.0.0.0");
}

builder.AddJavaScriptApp("playwright", "../../tests/playwright", "test")
    .WithReference(web)
    .WaitFor(web)
    .WithExplicitStart();

builder.Build().Run();
