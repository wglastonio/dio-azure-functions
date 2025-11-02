using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Cosmos;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;

namespace Tsunami.fnGetMovieDetail;

public class fnGetMovieDetail
{
    private readonly ILogger<fnGetMovieDetail> _logger;
    private readonly CosmosClient _cosmosClient;

    public fnGetMovieDetail(ILogger<fnGetMovieDetail> logger, CosmosClient cosmosClient)
    {
        _logger = logger;
        _cosmosClient = cosmosClient;
    }

    [Function("fnGetMovieDetail")]
    public async Task<HttpResponseData> Run([HttpTrigger(AuthorizationLevel.Function, "get")] HttpRequestData req)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");

        var container = _cosmosClient
                        .GetContainer(Environment.GetEnvironmentVariable("ContainerName") ??
                                        throw new InvalidOperationException("ContainerName is not set."),
                                      Environment.GetEnvironmentVariable("DatabaseName") ??
                                        throw new InvalidOperationException("DatabaseName is not set."));

        var movieId = req.Query["Id"];

        if (string.IsNullOrWhiteSpace(movieId))
        {
            var badResponse = req.CreateResponse(System.Net.HttpStatusCode.BadRequest);
            await badResponse.WriteStringAsync("Please provide a valid movie Id in the query string.");
            return badResponse;
        }

        var sqlQueryText = "SELECT * FROM c WHERE c.Id = @movieId";
        QueryDefinition queryDefinition = new QueryDefinition(sqlQueryText)
                                                .WithParameter("@movieId", movieId.ToString());

        var queryResultSetIterator = container.GetItemQueryIterator<MovieResult>(queryDefinition);
        List<MovieResult> movies = new List<MovieResult>();
        while (queryResultSetIterator.HasMoreResults)
        {
            FeedResponse<MovieResult> currentResultSet = await queryResultSetIterator.ReadNextAsync();
            foreach (var movie in currentResultSet)
            {
                movies.Add(movie);
            }
        }

        if (movies.Count == 0)
        {
            return req.CreateResponse(System.Net.HttpStatusCode.NotFound);
        }

        var responseMessage = req.CreateResponse(System.Net.HttpStatusCode.OK);
        await responseMessage.WriteAsJsonAsync(movies.First());
        return responseMessage;
    }
}