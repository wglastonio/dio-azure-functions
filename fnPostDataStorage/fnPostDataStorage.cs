using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;

namespace Tsunami.fnPostDataStorage;

public class fnPostDataStorage
{
    private readonly ILogger<fnPostDataStorage> _logger;

    public fnPostDataStorage(ILogger<fnPostDataStorage> logger)
    {
        _logger = logger;
    }

    [Function("fnPostDataStorage")]
    public async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequest req)
    {
        _logger.LogInformation("C# HTTP trigger function processed a request.");

        try
        {
            if (!req.Headers.TryGetValue("file-type", out var fileTypeHeader))
            {
                return new BadRequestObjectResult("Missing 'file-type' header.");
            }
            var fileType = fileTypeHeader.ToString().ToLower();
            var form = await req.ReadFormAsync();
            var fileContent = form.Files["file"];

            if (fileContent == null || fileContent.Length == 0)
            {
                return new BadRequestObjectResult("No file uploaded.");
            }

            if (Environment.GetEnvironmentVariable("AzureWebJobsStorage") == null)
            {
                return new BadRequestObjectResult("Storage connection string is not configured.");
            }

            string connection_string = Environment.GetEnvironmentVariable("AzureWebJobsStorage") ?? string.Empty;
            string container_name = fileType == "image" ? "images" : fileType == "video" ? "videos" : null ?? "others";

            BlobClient blobClient = new BlobClient(connection_string, container_name, fileContent.FileName);
            BlobContainerClient containerClient = new BlobContainerClient(connection_string, container_name);

            await containerClient.CreateIfNotExistsAsync();
            await containerClient.SetAccessPolicyAsync(PublicAccessType.BlobContainer);

            string blobName = fileContent.FileName;
            var blob = containerClient.GetBlobClient(blobName);

            using (var stream = fileContent.OpenReadStream())
            {
                await blob.UploadAsync(stream, overwrite: true);
            }
            _logger.LogInformation($"File uploaded to Blob Storage: {blob.Uri}");
            return new OkObjectResult(new { fileUrl = blob.Uri.ToString() });
        }
        catch (System.Exception ex)
        {
            _logger.LogError($"Error uploading file to Blob Storage: {ex.Message}");
            return new StatusCodeResult(StatusCodes.Status500InternalServerError);
        }
    }
}