using Microsoft.Azure.Cosmos;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = FunctionsApplication.CreateBuilder(args);

builder.ConfigureFunctionsWebApplication();

builder.Services
    .AddApplicationInsightsTelemetryWorkerService()
    .ConfigureFunctionsApplicationInsights()
    .AddSingleton (s =>
    {
        string cosmosDbConnectionString = Environment.GetEnvironmentVariable("CosmosDBConnectionString") ??
                                          throw new InvalidOperationException("CosmosDBConnectionString is not set.");

        return new CosmosClient(cosmosDbConnectionString);
    });

builder.Build().Run();
