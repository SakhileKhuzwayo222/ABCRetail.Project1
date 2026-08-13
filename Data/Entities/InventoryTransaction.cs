namespace ABCRetail.Project1.Data.Entities;

public class InventoryTransaction
{
    public int Id { get; set; }

    public string ProductId { get; set; } = string.Empty;

    public int QuantityChange { get; set; }

    public string TransactionType { get; set; } = string.Empty;

    public string ReferenceNumber { get; set; } = string.Empty;

    public DateTime TransactionDate { get; set; }

    public string Status { get; set; } = "Pending";
}
