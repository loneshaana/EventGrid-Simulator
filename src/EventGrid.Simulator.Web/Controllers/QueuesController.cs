using Azure.Storage.Queues;
using Microsoft.AspNetCore.Mvc;

namespace EventGrid.Simulator.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QueuesController : ControllerBase
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<QueuesController> _logger;

    public QueuesController(IConfiguration configuration, ILogger<QueuesController> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> GetQueues(CancellationToken cancellationToken)
    {
        try
        {
            var connectionString = _configuration["AzuriteConnectionString"] ?? "UseDevelopmentStorage=true";
            var queueServiceClient = new QueueServiceClient(connectionString);

            var queues = new List<string>();

            await foreach (var queue in queueServiceClient.GetQueuesAsync(cancellationToken: cancellationToken))
            {
                queues.Add(queue.Name);
            }

            _logger.LogInformation("Retrieved {QueueCount} queues from Azurite", queues.Count);

            return Ok(queues);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching queues from Azurite");
            return StatusCode(500, new { error = "Failed to fetch queues. Is Azurite running?" });
        }
    }
}
