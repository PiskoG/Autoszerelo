using Autoszerelo.Api.Data;
using Autoszerelo.Api.Models;
using Autoszerelo.Api.Repositories;
using Autoszerelo.Contracts.Enums;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Autoszerelo.Tests;

public class JobRepositoryUnitTests : IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AppDbContext _context;
    private readonly JobRepository _repository;

    public JobRepositoryUnitTests()
    {
        _connection = new SqliteConnection("Data Source=:memory:");
        _connection.Open();
        var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlite(_connection).Options;
        _context = new AppDbContext(options);
        _context.Database.EnsureCreated();
        _repository = new JobRepository(_context);
    }

    [Fact]
    public async Task JobsInEveryStatus_CountOpenJobsAsync_CountsOnlyNotCompletedJobs()
    {
        // Arrange
        var customer = new Customer { Name = "Kiss Péter", Address = "Debrecen", Email = "kiss@example.com" };
        customer.Jobs.Add(CreateJob(JobStatus.Recorded));
        customer.Jobs.Add(CreateJob(JobStatus.InProgress));
        customer.Jobs.Add(CreateJob(JobStatus.Completed));
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();
        _context.ChangeTracker.Clear();

        // Act
        var result = await _repository.CountOpenJobsAsync();

        // Assert
        Assert.Equal(2, result);
    }

    [Fact]
    public async Task ExistingJob_GetJobAsync_LoadsCustomer()
    {
        // Arrange
        var customer = new Customer { Name = "Kiss Péter", Address = "Debrecen", Email = "kiss@example.com" };
        var job = CreateJob(JobStatus.Recorded);
        customer.Jobs.Add(job);
        _context.Customers.Add(customer);
        await _context.SaveChangesAsync();
        _context.ChangeTracker.Clear();

        // Act
        var result = await _repository.GetJobAsync(job.Id);

        // Assert
        Assert.NotNull(result);
        Assert.NotNull(result.Customer);
        Assert.Equal("Kiss Péter", result.Customer.Name);
    }

    private static Job CreateJob(JobStatus status)
    {
        return new Job
        {
            LicensePlate = "ABC-123",
            ManufacturingYear = 2015,
            Category = JobCategory.Engine,
            Description = "Teszt hiba",
            Severity = 5,
            Status = status,
            RepairLog = status == JobStatus.Completed ? "Kész" : null,
        };
    }

    public void Dispose()
    {
        _context.Dispose();
        _connection.Dispose();
    }
}