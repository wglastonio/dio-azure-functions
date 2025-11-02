using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace Tsunami.fnPostDatabase;

public class fnPostDatabase
{
    private readonly ILogger<fnPostDatabase> _logger;

    public fnPostDatabase(ILogger<fnPostDatabase> logger)
    {
        _logger = logger;
    }

    [Function("fnPostDatabase")]
    [CosmosDBOutput(
        "DatabaseName",
        "ContainerName",
        Connection = "CosmosDBConnectionString",
        CreateIfNotExists = true,
        PartitionKey = "/id")]
    public async Task<object?> Run([HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequest req)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");

        MovieRequest? movieRequest = null;
        var videoContent = await new StreamReader(req.Body).ReadToEndAsync();

        try
        {
            movieRequest = JsonConvert.DeserializeObject<MovieRequest>(videoContent) ??
                           throw new InvalidOperationException("Failed to deserialize movie request");
        }
        catch (Exception ex)
        {
            _logger.LogError($"Error deserializing request body: {ex.Message}");
            return new BadRequestObjectResult("Invalid request body");
        }

        return JsonConvert.SerializeObject(movieRequest);
    }
}