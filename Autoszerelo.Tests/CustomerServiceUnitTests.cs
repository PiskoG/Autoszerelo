using Autoszerelo.Api.Exceptions;
using Autoszerelo.Api.Models;
using Autoszerelo.Api.Repositories;
using Autoszerelo.Api.Services;
using NSubstitute;

namespace Autoszerelo.Tests;

public class CustomerServiceUnitTests
{
    private readonly ICustomerRepository _mockedRepository 
    = Substitute.For<ICustomerRepository>();

    private readonly CustomerService _service;

    public CustomerServiceUnitTests()
    {
        _service = new CustomerService(_mockedRepository);
    }

    [Fact]
    public void NullRepository_CreateCustomerService_ThrowsArgumentNullException()
    {
        // Act
        var caughtException = Record.Exception(() => new CustomerService(null!));

        // Assert
        var exception = Assert.IsType<ArgumentNullException>(caughtException);
        Assert.Equal("customerRepository", exception.ParamName);
    }

    [Fact]
    public async Task NullCustomer_AddCustomerAsync_ThrowsExceptionWOAccessingRepository()
    {
        // Act
        var caughtException = await Record.ExceptionAsync(() => _service.AddCustomerAsync(null!));

        // Assert
        var exception = Assert.IsType<ArgumentNullException>(caughtException);
        Assert.Empty(_mockedRepository.ReceivedCalls());
        Assert.Equal("customer", exception.ParamName);
    }

    [Fact]
    public async Task ExistingCustomer_UpdateCustomerAsync_UpdatesFieldsAndSaves()
    {
        var customer = new Customer{ Id = 142012, Name = "Régi Név", Address = "Régi cím", Email = "regi@example.com" };
        var updateCostumer = new Customer { Name = "Új Név", Address = "Új cím", Email = "uj@example.com" };
        _mockedRepository.GetCustomerAsync(customer.Id).Returns(customer); 
        
        await _service.UpdateCustomerAsync(customer.Id, updateCostumer);
        
        Assert.Equal(_service.GetCustomerAsync(142012).Result.Name, updateCostumer.Name);
        Assert.Equal(_service.GetCustomerAsync(142012).Result.Address, customer.Address);
        Assert.Equal(_service.GetCustomerAsync(142012).Result.Email, customer.Email);
        await _mockedRepository.Received(1).SaveChangesAsync();
        
    }

    [Fact]
    public async Task MissingCustomer_UpdateCustomerAsync_ThrowsWithoutSaving()
    {
        _mockedRepository.GetCustomerAsync(4536189).Returns((Customer?)null);
        
        var caughtException = await Record.ExceptionAsync(() =>
            _service.UpdateCustomerAsync(4536189, new Customer()));
        
        var exception = Assert.IsType<EntityNotFoundException>(caughtException);
        Assert.Contains("4536189", exception.Message);
        _mockedRepository.DidNotReceive().SaveChangesAsync();
        
    }
    
    
}