var builder = DistributedApplication.CreateBuilder(args);

var apiService = builder.AddProject<Projects.RFTG_ApiService>("apiservice")
    .WithHttpHealthCheck("/health");

var web = builder.AddProject<Projects.RFTG_Web>("webfrontend")
    .WithHttpEndpoint(port: 5080, name: "lan-http", isProxied: false)
    .WithHttpsEndpoint(port: 5443, name: "lan-https", isProxied: false)
    .WithEndpoint("lan-http", e => e.TargetHost = "0.0.0.0")
    .WithEndpoint("lan-https", e => e.TargetHost = "0.0.0.0")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(apiService)
    .WaitFor(apiService);

builder.AddJavaScriptApp("playwright", "../../tests/playwright", "test")
    .WithReference(web)
    .WaitFor(web)
    .WithExplicitStart();

builder.Build().Run();
