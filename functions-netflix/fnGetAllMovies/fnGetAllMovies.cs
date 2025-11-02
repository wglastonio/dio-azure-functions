using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.WebJobs;
using Microsoft.Azure.WebJobs.Extensions.Http;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

public static class fnGetAllMovies
{
    [FunctionName("GetAllMovies")]
    public static async Task<IActionResult> Run(
        [HttpTrigger(AuthorizationLevel.Function, "get", Route = "movies")] HttpRequest req,
        ILogger log)
    {
        log.LogInformation("C# HTTP trigger function processed a request to get all movies.");

        // Simulate fetching movie data
        var movies = new List<MovieResult>
        {
            new MovieResult { Id = 1, Title = "Movie 1", Genre = "Action" },
            new MovieResult { Id = 2, Title = "Movie 2", Genre = "Comedy" },
            new MovieResult { Id = 3, Title = "Movie 3", Genre = "Drama" }
        };

        return new OkObjectResult(movies);
    }
}

public class MovieResult
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Genre { get; set; }
}