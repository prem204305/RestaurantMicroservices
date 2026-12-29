namespace PaymentService.Contracts;

public class OrderCreatedEvent
{
    public Guid EventId { get; set; }
    public int OrderId { get; set; }
    public int CustomerId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime CreatedAt { get; set; }

 
}
