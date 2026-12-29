
using OrderService.Contracts;
using System.Net;
using System.Net.Http.Json;

namespace OrderService.Clients;

public class CustomerApiClient
{
    private readonly HttpClient _httpClient;
    public CustomerApiClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }
    public async Task<CustomerResponseDto?> GetCustomerByIdAsync(int customerId)
    {
        var response = await _httpClient.GetAsync(
            $"api/customers/{customerId}");

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<CustomerResponseDto>();
    }
}
