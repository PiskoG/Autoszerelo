using Autoszerelo.Api.Data;
using Autoszerelo.Api.Models;
using Autoszerelo.Api.Repositories;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Autoszerelo.Tests;

public class CustomerRepositoryUnitTests : IDisposable
{
    private readonly SqliteConnection  _connection;
    private readonly AppDbContext _dbContext;
    private readonly CustomerRepository _repository;

    public CustomerRepositoryUnitTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;
        _dbContext = new AppDbContext(options);
        _dbContext.Database.EnsureCreated();
        _repository = new CustomerRepository(_dbContext);
    }

    [Fact]
    public async Task NewCustomer_AddCustomerAndSaveChangesAsync_GeneratedIdAndPersistCustomer()
    {
        var customer = new Customer()
        {
            Name = "Test",
            Address = "Test 4211 asd, 1.",
            Email = "a@unideb.hu"
        };
        
        _repository.AddCustomer(customer);
        await _repository.SaveChangesAsync();
        _dbContext.ChangeTracker.Clear();
        
        Assert.True(customer.Id > 0);
        var persisted = await _repository.GetCustomerAsync(customer.Id);
        Assert.Equal(customer.Name, persisted.Name);
        Assert.Equal(customer.Address, persisted.Address);
        Assert.Equal(customer.Email, persisted.Email);
        
    }

    [Fact]
    public async Task MissingId_GetCustomerAsync_ReturnsNull()
    {
        var result = await _repository.GetCustomerAsync(45673812);
        
        Assert.Null(result);
    }

    [Fact]
    public async Task UnorderedCustomers_GetCustomersAsync_ReturnsCustomersOrderedByNameWithoutTracking()
    {
        var zoltan = new Customer()
        {
            Name = "Zoltan",
        };
        var anna = new Customer()
        {
            Name = "Anna",
        };
        await SeedAsync(zoltan, anna);
        
        var result = await _repository.GetCustomersAsync();
        
        Assert.Equal(new[] { anna.Id, zoltan.Id }, result.Select(customer => customer.Id));
        Assert.Empty(_dbContext.ChangeTracker.Entries());
    }

    [Fact]
    public async Task CustomerWithJob_DeleteCustomerAndSaveChangesAsync_RemovesCustomerAndItsJobs()
    {
        var customer = new Customer()
        {
            Name = "Test",
            Address = "Test 4211 asd, 1.",
            Email = "csmaklo@unideb.hu"
        };
        customer.Jobs.Add(new Job()
            {
                LicensePlate = "ABC-123",
                ManufacturingYear = 2015,
                Description = "Kopott fékbetét",
                Severity = 3
            }
        );
        var otherCustomer = new Customer()
        {
            Name = "other customer Anna lajos",
        };
        await SeedAsync(customer, otherCustomer);
        var customerToDelete = await _repository.GetCustomerAsync(customer.Id);
        
        _repository.DeleteCustomer(customerToDelete!);
        await _repository.SaveChangesAsync();
        _dbContext.ChangeTracker.Clear();
        
        Assert.Equal(otherCustomer.Id, (await _dbContext.Customers.SingleAsync()).Id);
        Assert.Empty(await _dbContext.Jobs.ToListAsync());
    }
    
    
    
    
    private async Task SeedAsync(params Customer[] customers)
    {
        _dbContext.Customers.AddRange(customers);
        await _dbContext.SaveChangesAsync();
        _dbContext.ChangeTracker.Clear();
    }
    
    public void Dispose()
    {
        _dbContext.Dispose();
        _connection.Dispose();
    }
}