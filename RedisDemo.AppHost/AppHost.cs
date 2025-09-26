var builder = DistributedApplication.CreateBuilder(args);

var cache = builder.AddAzureRedisEnterprise("cache");

var apiService = builder.AddProject<Projects.RedisDemo_ApiService>("apiservice")
    .WithHttpHealthCheck("/health");

builder.AddProject<Projects.RedisDemo_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(cache).WaitFor(cache)
    .WithReference(apiService).WaitFor(apiService);

builder.Build().Run();
