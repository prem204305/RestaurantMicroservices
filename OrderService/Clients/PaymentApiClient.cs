

using OrderService.Contracts;
using System.Net.Http.Json;

namespace OrderService.Clients;

public class PaymentApiClient
{
    public readonly HttpClient _httpClient;

    public PaymentApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<PaymentResponseDto> InitiatePaymentAsync(
        InitiatePaymentRequestDto request)
    {
        var response = await _httpClient.PostAsJsonAsync(
            "api/payments", request);

        response.EnsureSuccessStatusCode();

        var payment = await response.Content
            .ReadFromJsonAsync<PaymentResponseDto>();

        return payment ?? throw new InvalidOperationException(
            "PaymentService returned an empty response.");
    }

}
