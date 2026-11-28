using System.Globalization;

namespace Autoszerelo.Contracts.Customers;

public class CustomerDto
{
    public int Id { get; set; }
    public string Name { get; set; } = String.Empty;
    public string Address { get; set; } = String.Empty;
    public string Email { get; set; } = String.Empty;
}