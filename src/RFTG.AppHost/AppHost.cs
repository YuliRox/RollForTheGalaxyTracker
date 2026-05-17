var builder = DistributedApplication.CreateBuilder(args);

var apiService = builder.AddProject<Projects.RFTG_ApiService>("apiservice")
    .WithHttpHealthCheck("/health");

builder.AddProject<Projects.RFTG_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(apiService)
    .WaitFor(apiService);

builder.Build().Run();
