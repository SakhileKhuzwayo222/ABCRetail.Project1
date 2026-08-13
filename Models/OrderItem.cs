namespace ABCRetail.Project1.Models;

public class OrderItem
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public string ProductId { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal TotalPrice { get; set; }

    public Order? Order { get; set; }
}
