#:package Aspire.Hosting.Redis@9.5.1
#:sdk Aspire.AppHost.Sdk@9.5.1
#:project AspireAppsinglehost.ApiService
#:project AspireAppsinglehost.Web
var builder = DistributedApplication.CreateBuilder(args);

var cache = builder.AddRedis("cache");

var apiservice = builder.AddProject<Projects.AspireAppsinglehost_ApiService>("apiservice");

builder.AddProject<Projects.AspireAppsinglehost_Web>("web")
  .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
   .WithReference(apiservice)
   .WaitFor(apiservice)
   .WithReference(cache)
    .WaitForStart(cache);

builder.Build().Run();
