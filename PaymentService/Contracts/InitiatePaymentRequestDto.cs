namespace PaymentService.Contracts;

public class InitiatePaymentRequestDto
{
    public int OrderId { get; set; }

    public decimal Amount { get; set; }

    public string PaymentMethod { get; set; } = string.Empty;
}
