var builder = DistributedApplication.CreateBuilder(args);
var redisConnectString = builder.AddConnectionString("GcpRedisCloud");

var apiService = builder.AddProject<Projects.AspireAppFirst_ApiService>("apiservice")
    .WithHttpHealthCheck("/health")
    .WithReference(redisConnectString);

builder.AddProject<Projects.AspireAppFirst_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(apiService)
    .WaitFor(apiService);

builder.Build().Run();
