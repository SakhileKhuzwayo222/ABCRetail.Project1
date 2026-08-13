using Azure;
using Azure.Data.Tables;
using ABCRetail.Project1.Models;

namespace ABCRetail.Project1.Services.AzureStorage;

public class CustomerTableService
{
    private readonly TableClient _tableClient;

    public CustomerTableService(TableServiceClient tableServiceClient)
    {
        _tableClient = tableServiceClient.GetTableClient("Customers");
    }

    public async Task EnsureTableAsync(
        CancellationToken cancellationToken = default)
    {
        await _tableClient.CreateIfNotExistsAsync(
            cancellationToken);
    }

    public async Task CreateAsync(
        Customer customer,
        CancellationToken cancellationToken = default)
    {
        customer.PartitionKey = "Customers";

        if (string.IsNullOrWhiteSpace(customer.RowKey))
        {
            customer.RowKey = Guid.NewGuid().ToString();
        }

        await _tableClient.AddEntityAsync(
            customer,
            cancellationToken);
    }

    public async Task<Customer?> GetByIdAsync(
        string id,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _tableClient.GetEntityAsync<Customer>(
                "Customers",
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

    public async Task<List<Customer>> GetAllAsync(
        CancellationToken cancellationToken = default)
    {
        var customers = new List<Customer>();

        await foreach (var customer in _tableClient.QueryAsync<Customer>(
            cancellationToken: cancellationToken))
        {
            customers.Add(customer);
        }

        return customers
            .OrderBy(c => c.LastName)
            .ThenBy(c => c.FirstName)
            .ToList();
    }

    public async Task UpdateAsync(
        Customer customer,
        CancellationToken cancellationToken = default)
    {
        await _tableClient.UpdateEntityAsync(
            customer,
            customer.ETag,
            TableUpdateMode.Replace,
            cancellationToken);
    }

    public async Task DeleteAsync(
        string id,
        CancellationToken cancellationToken = default)
    {
        await _tableClient.DeleteEntityAsync(
            "Customers",
            id,
            cancellationToken: cancellationToken);
    }
}
