using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

public class ProductChangeFeed
{
    private readonly ILogger<ProductChangeFeed> _logger;

    public ProductChangeFeed(ILogger<ProductChangeFeed> logger)
    {
        _logger = logger;
    }

    [Function("ItemsListener")]
    public void Run(
        [CosmosDBTrigger(
            databaseName: "cosmicworks",
            containerName: "products",
            Connection = "CosmosDBConnection",
            LeaseContainerName = "productslease",
            CreateLeaseContainerIfNotExists = true)]
        IReadOnlyList<Product> input)
    {
        _logger.LogInformation("# Modified Items:\t{Count}", input?.Count ?? 0);

        if (input is null) return;

        foreach (Product item in input)
        {
            _logger.LogInformation("Detected Operation:\t{Id}", item.Id);
        }
    }
}