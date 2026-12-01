using Autoszerelo.Api.Exceptions;
using Autoszerelo.Api.Models;
using Autoszerelo.Api.Repositories;
using Autoszerelo.Api.Services;
using NSubstitute;
using Xunit;

namespace Autoszerelo.Tests;

public class CustomerServiceUnitTests
{
    private readonly ICustomerRepository _mockedRepository = Substitute.For<ICustomerRepository>();
    private readonly CustomerService _service;

    public CustomerServiceUnitTests()
    {
        _service = new CustomerService(_mockedRepository);
    }

    [Fact]
    public void NullRepository_CreateCustomerService_ThrowsArgumentNullException()
    {
        var caughtException = Record.Exception(() => new CustomerService(null!));

        var exception = Assert.IsType<ArgumentNullException>(caughtException);
        Assert.Equal("customerRepository", exception.ParamName);
    }

    [Fact]
    public async Task Customers_GetCustomersAsync_ReturnsRepositoryResult()
    {
        var customers = new List<Customer> { new() { Id = 1 }, new() { Id = 2 } };
        _mockedRepository.GetCustomersAsync().Returns(customers);

        var result = await _service.GetCustomersAsync();

        Assert.Same(customers, result);
    }

    [Fact]
    public async Task ExistingCustomer_GetCustomerAsync_ReturnsCustomer()
    {
        var customer = new Customer { Id = 7 };
        _mockedRepository.GetCustomerAsync(7).Returns(customer);

        var result = await _service.GetCustomerAsync(7);

        Assert.Same(customer, result);
    }

    [Fact]
    public async Task MissingCustomer_GetCustomerAsync_ThrowsEntityNotFoundException()
    {
        _mockedRepository.GetCustomerAsync(99).Returns((Customer?)null);

        var caughtException = await Record.ExceptionAsync(() => _service.GetCustomerAsync(99));

        Assert.IsType<EntityNotFoundException>(caughtException);
    }

    [Fact]
    public async Task NullCustomer_AddCustomerAsync_ThrowsWithoutAccessingRepository()
    {
        var caughtException = await Record.ExceptionAsync(() => _service.AddCustomerAsync(null!));

        var exception = Assert.IsType<ArgumentNullException>(caughtException);
        Assert.Equal("customer", exception.ParamName);
        Assert.Empty(_mockedRepository.ReceivedCalls());
    }

    [Fact]
    public async Task NewCustomer_AddCustomerAsync_AddsSavesAndReturnsGeneratedId()
    {
        // Arrange
        var customer = new Customer { Name = "Teszt Elek", Address = "Debrecen", Email = "teszt@unideb.hu" };
        _mockedRepository.SaveChangesAsync().Returns(_ =>
        {
            customer.Id = 42;   // ezt csinálná az EF mentéskor
            return Task.CompletedTask;
        });

        // Act
        var id = await _service.AddCustomerAsync(customer);

        // Assert
        Assert.Equal(42, id);
        _mockedRepository.Received(1).AddCustomer(customer);
        await _mockedRepository.Received(1).SaveChangesAsync();
    }

    [Fact]
    public async Task ExistingCustomer_UpdateCustomerAsync_UpdatesFieldsAndSaves()
    {
        // Arrange
        var customer = new Customer { Id = 142012, Name = "Régi Név", Address = "Régi cím", Email = "regi@example.com" };
        var updateCustomer = new Customer { Name = "Új Név", Address = "Új cím", Email = "uj@example.com" };
        _mockedRepository.GetCustomerAsync(customer.Id).Returns(customer);

        // Act
        await _service.UpdateCustomerAsync(customer.Id, updateCustomer);

        // Assert
        Assert.Equal(142012, customer.Id);
        Assert.Equal(updateCustomer.Name, customer.Name);
        Assert.Equal(updateCustomer.Address, customer.Address);
        Assert.Equal(updateCustomer.Email, customer.Email);
        await _mockedRepository.Received(1).SaveChangesAsync();
    }

    [Fact]
    public async Task NullCustomer_UpdateCustomerAsync_ThrowsWithoutAccessingRepository()
    {
        var caughtException = await Record.ExceptionAsync(() => _service.UpdateCustomerAsync(1, null!));

        var exception = Assert.IsType<ArgumentNullException>(caughtException);
        Assert.Equal("customer", exception.ParamName);
        Assert.Empty(_mockedRepository.ReceivedCalls());
    }

    [Fact]
    public async Task MissingCustomer_UpdateCustomerAsync_ThrowsWithoutSaving()
    {
        _mockedRepository.GetCustomerAsync(4536189).Returns((Customer?)null);

        var caughtException = await Record.ExceptionAsync(
            () => _service.UpdateCustomerAsync(4536189, new Customer()));

        var exception = Assert.IsType<EntityNotFoundException>(caughtException);
        Assert.Contains("4536189", exception.Message);
        await _mockedRepository.DidNotReceive().SaveChangesAsync();
    }

    [Fact]
    public async Task ExistingCustomer_DeleteCustomerAsync_DeletesAndSaves()
    {
        var customer = new Customer { Id = 5 };
        _mockedRepository.GetCustomerAsync(5).Returns(customer);

        await _service.DeleteCustomerAsync(5);

        _mockedRepository.Received(1).DeleteCustomer(customer);
        await _mockedRepository.Received(1).SaveChangesAsync();
    }

    [Fact]
    public async Task MissingCustomer_DeleteCustomerAsync_ThrowsWithoutDeletingOrSaving()
    {
        _mockedRepository.GetCustomerAsync(99).Returns((Customer?)null);

        var caughtException = await Record.ExceptionAsync(() => _service.DeleteCustomerAsync(99));

        Assert.IsType<EntityNotFoundException>(caughtException);
        _mockedRepository.DidNotReceive().DeleteCustomer(Arg.Any<Customer>());
        await _mockedRepository.DidNotReceive().SaveChangesAsync();
    }
}