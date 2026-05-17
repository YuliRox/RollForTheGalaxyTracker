var builder = DistributedApplication.CreateBuilder(args);

var apiService = builder.AddProject<Projects.RFTG_ApiService>("apiservice")
    .WithHttpHealthCheck("/health");

builder.AddProject<Projects.RFTG_Web>("webfrontend")
    .WithHttpEndpoint(port: 5080, name: "lan", isProxied: false)
    .WithEndpoint("lan", e => e.TargetHost = "0.0.0.0")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(apiService)
    .WaitFor(apiService);

builder.Build().Run();
