using Autoszerelo.Api.Models;
using Autoszerelo.Contracts.Customers;

namespace Autoszerelo.Api.Mappers;

public static class CustomerMappers
{
    public static Customer ToEntity(this CustomerRequest request) =>
        new()
        {
            Name = request.Name.Trim(),
            Address = request.Address.Trim(),
            Email = request.Email.Trim(),
        };

    public static CustomerDto toDto(this Customer entity) =>
        new()
        {
            Id = entity.Id,
            Name = entity.Name,
            Address = entity.Address.Trim(),
            Email = entity.Email
        };
    
    public static List<CustomerDto> ToDto(this List<Customer> entities)=>
        entities.Select(entity => entity.toDto()).ToList();
}