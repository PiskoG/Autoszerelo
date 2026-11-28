namespace Autoszerelo.Contracts.Customers;

public class GetCustomersResponse
{
    public List<CustomerDto> Customers { get; set; } = new();
}