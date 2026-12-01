using System.Net.Http.Json;
using Autoszerelo.Contracts.Customers;

namespace Autoszerelo.Frontend.Services;

public class CustomerApiClient(HttpClient httpClient)
{
    public async Task<List<CustomerDto>> GetCustomersAsync()
    {
        var response = await httpClient.
            GetFromJsonAsync<GetCustomersResponse>("Customer");
        return response?.Customers ?? new List<CustomerDto>();
    }

    public async Task<int> AddCustomerAsync(CustomerRequest request)
    {
        using var response = await httpClient.PostAsJsonAsync("Customer", request);
        response.EnsureSuccessStatusCode();
        var result = await response.Content.ReadFromJsonAsync<AddCustomerResponse>();
        return result!.Id;
    }

    public async Task UpdateCustomerAsync(int id, CustomerRequest request)
    {
        using var response = await httpClient.PutAsJsonAsync($"Customer/{id}", request);
        response.EnsureSuccessStatusCode();
    }

    public async Task DeleteCustomerAsync(int id)
    {
        using var response = await httpClient.DeleteAsync($"Customer/{id}");
        response.EnsureSuccessStatusCode();
    }
    
}