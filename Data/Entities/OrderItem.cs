namespace ABCRetail.Project1.Data.Entities;

public class OrderItem
{
    public int Id { get; set; }

    public int OrderId { get; set; }

    public string ProductId { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal LineTotal { get; set; }

    public Order Order { get; set; } = null!;
}
