namespace OrderService.Contracts;

public class InitiateOrderPaymentRequestDto
{
    public string PaymentMethod { get; set; } = string.Empty;
}
