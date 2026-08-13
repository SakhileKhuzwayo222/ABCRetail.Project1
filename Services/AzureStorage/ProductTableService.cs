using Azure;
using Azure.Data.Tables;
using ABCRetail.Project1.Models;

namespace ABCRetail.Project1.Services.AzureStorage;

public class ProductTableService
{
    private readonly TableClient _tableClient;

    public ProductTableService(TableServiceClient tableServiceClient)
    {
        _tableClient = tableServiceClient.GetTableClient("Products");
    }

    public async Task EnsureTableAsync(
        CancellationToken cancellationToken = default)
    {
        await _tableClient.CreateIfNotExistsAsync(
            cancellationToken);
    }

    public async Task CreateAsync(
        Product product,
        CancellationToken cancellationToken = default)
    {
        product.PartitionKey = "Products";

        if (string.IsNullOrWhiteSpace(product.RowKey))
        {
            product.RowKey = Guid.NewGuid().ToString();
        }

        await _tableClient.AddEntityAsync(
            product,
            cancellationToken);
    }

    public async Task<Product?> GetByIdAsync(
        string id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _tableClient.GetEntityAsync<Product>(
                "Products",
                id,
                cancellationToken: cancellationToken);

            return response.Value;
        }
        catch (RequestFailedException ex)
            when (ex.Status == 404)
        {
            return null;
        }
    }

    public async Task<List<Product>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var products = new List<Product>();

        await foreach (var product in _tableClient.QueryAsync<Product>(
            cancellationToken: cancellationToken))
        {
            products.Add(product);
        }

        return products
            .OrderBy(p => p.Name)
            .ToList();
    }

    public async Task UpdateAsync(
        Product product,
        CancellationToken cancellationToken = default)
    {
        await _tableClient.UpdateEntityAsync(
            product,
            product.ETag,
            TableUpdateMode.Replace,
            cancellationToken);
    }

    public async Task DeleteAsync(
        string id,
        CancellationToken cancellationToken = default)
    {
        await _tableClient.DeleteEntityAsync(
            "Products",
            id,
            cancellationToken: cancellationToken);
    }
}
