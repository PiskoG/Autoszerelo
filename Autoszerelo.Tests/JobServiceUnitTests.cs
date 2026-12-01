using Autoszerelo.Api.Exceptions;
using Autoszerelo.Api.Models;
using Autoszerelo.Api.Repositories;
using Autoszerelo.Api.Services;
using Autoszerelo.Contracts.Enums;
using NSubstitute;
using Xunit;

namespace Autoszerelo.Tests.Services;

public class JobServiceUnitTests
{
    private const int CurrentYear = 2026;

    private readonly IJobRepository _jobRepository = Substitute.For<IJobRepository>();
    private readonly ICustomerRepository _customerRepository = Substitute.For<ICustomerRepository>();
    private readonly IWorkHourEstimator _estimator = Substitute.For<IWorkHourEstimator>();
    private readonly TimeProvider _timeProvider = Substitute.For<TimeProvider>();
    private readonly JobService _service;

    public JobServiceUnitTests()
    {
        _timeProvider.GetUtcNow().Returns(new DateTimeOffset(CurrentYear, 6, 1, 12, 0, 0, TimeSpan.Zero));
        _service = new JobService(_jobRepository, _customerRepository, _estimator, _timeProvider);
    }

    // ---------- Konstruktor ----------

    [Theory]
    [InlineData("jobRepository")]
    [InlineData("customerRepository")]
    [InlineData("estimator")]
    [InlineData("timeProvider")]
    public void NullDependency_CreateJobService_ThrowsArgumentNullException(string paramName)
    {
        var caughtException = Record.Exception(() => new JobService(
            paramName == "jobRepository" ? null! : _jobRepository,
            paramName == "customerRepository" ? null! : _customerRepository,
            paramName == "estimator" ? null! : _estimator,
            paramName == "timeProvider" ? null! : _timeProvider));

        var exception = Assert.IsType<ArgumentNullException>(caughtException);
        Assert.Equal(paramName, exception.ParamName);
    }

    // ---------- Felvétel ----------

    [Fact]
    public async Task NewJob_AddJobAsync_SetsRecordedStatusAndEstimateThenSaves()
    {
        // Arrange
        var job = CreateJob(JobStatus.InProgress);   // a kliens "rossz" állapotot küld
        job.ManufacturingYear = 2014;                 // 12 éves autó
        _customerRepository.GetCustomerAsync(job.CustomerId).Returns(new Customer { Id = job.CustomerId });
        _jobRepository.CountOpenJobsAsync().Returns(3);
        _estimator.Estimate(JobCategory.Engine, 12, 6, 3).Returns(8.64m);
        _jobRepository.SaveChangesAsync().Returns(_ =>
        {
            job.Id = 10;
            return Task.CompletedTask;
        });

        // Act
        var id = await _service.AddJobAsync(job);

        // Assert
        Assert.Equal(10, id);
        Assert.Equal(JobStatus.Recorded, job.Status);
        Assert.Equal(8.64m, job.EstimatedHours);
        _jobRepository.Received(1).AddJob(job);
        await _jobRepository.Received(1).SaveChangesAsync();
    }

    [Fact]
    public async Task MissingCustomer_AddJobAsync_ThrowsBusinessRuleWithoutSaving()
    {
        // Arrange
        var job = CreateJob(JobStatus.Recorded);
        _customerRepository.GetCustomerAsync(job.CustomerId).Returns((Customer?)null);

        // Act
        var caughtException = await Record.ExceptionAsync(() => _service.AddJobAsync(job));

        // Assert
        Assert.IsType<BusinessRuleException>(caughtException);
        _jobRepository.DidNotReceive().AddJob(Arg.Any<Job>());
        await _jobRepository.DidNotReceive().SaveChangesAsync();
    }

    [Theory]
    [InlineData(1899)]
    [InlineData(CurrentYear + 1)]
    public async Task InvalidManufacturingYear_AddJobAsync_ThrowsBusinessRuleWithoutSaving(int year)
    {
        // Arrange
        var job = CreateJob(JobStatus.Recorded);
        job.ManufacturingYear = year;
        _customerRepository.GetCustomerAsync(job.CustomerId).Returns(new Customer { Id = job.CustomerId });

        // Act
        var caughtException = await Record.ExceptionAsync(() => _service.AddJobAsync(job));

        // Assert
        Assert.IsType<BusinessRuleException>(caughtException);
        await _jobRepository.DidNotReceive().SaveChangesAsync();
    }

    [Fact]
    public async Task NullJob_AddJobAsync_ThrowsWithoutAccessingRepositories()
    {
        var caughtException = await Record.ExceptionAsync(() => _service.AddJobAsync(null!));

        var exception = Assert.IsType<ArgumentNullException>(caughtException);
        Assert.Equal("job", exception.ParamName);
        Assert.Empty(_jobRepository.ReceivedCalls());
        Assert.Empty(_customerRepository.ReceivedCalls());
    }

    // ---------- Állapotváltás ----------

    [Theory]
    [InlineData(JobStatus.Recorded, JobStatus.Recorded)]
    [InlineData(JobStatus.Recorded, JobStatus.InProgress)]
    [InlineData(JobStatus.InProgress, JobStatus.Completed)]
    [InlineData(JobStatus.Completed, JobStatus.Completed)]
    public async Task AllowedStatusChange_UpdateJobAsync_SavesNewStatus(JobStatus from, JobStatus to)
    {
        // Arrange
        var existing = CreateJob(from, id: 1);
        _jobRepository.GetJobAsync(1).Returns(existing);

        // Act
        await _service.UpdateJobAsync(1, CreateJob(to));

        // Assert
        Assert.Equal(to, existing.Status);
        await _jobRepository.Received(1).SaveChangesAsync();
    }

    [Theory]
    [InlineData(JobStatus.Recorded, JobStatus.Completed)]     // átugrás
    [InlineData(JobStatus.InProgress, JobStatus.Recorded)]    // visszafelé
    [InlineData(JobStatus.Completed, JobStatus.InProgress)]   // visszafelé
    [InlineData(JobStatus.Completed, JobStatus.Recorded)]     // visszafelé
    public async Task ForbiddenStatusChange_UpdateJobAsync_ThrowsWithoutSaving(JobStatus from, JobStatus to)
    {
        // Arrange
        var existing = CreateJob(from, id: 1);
        _jobRepository.GetJobAsync(1).Returns(existing);

        // Act
        var caughtException = await Record.ExceptionAsync(() => _service.UpdateJobAsync(1, CreateJob(to)));

        // Assert
        Assert.IsType<BusinessRuleException>(caughtException);
        Assert.Equal(from, existing.Status);
        await _jobRepository.DidNotReceive().SaveChangesAsync();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task CompletedWithoutRepairLog_UpdateJobAsync_ThrowsWithoutSaving(string? repairLog)
    {
        // Arrange
        var existing = CreateJob(JobStatus.InProgress, id: 1);
        _jobRepository.GetJobAsync(1).Returns(existing);
        var update = CreateJob(JobStatus.Completed);
        update.RepairLog = repairLog;

        // Act
        var caughtException = await Record.ExceptionAsync(() => _service.UpdateJobAsync(1, update));

        // Assert
        Assert.IsType<BusinessRuleException>(caughtException);
        await _jobRepository.DidNotReceive().SaveChangesAsync();
    }

    // ---------- Becslés módosításkor ----------

    [Fact]
    public async Task OnlyStatusChanged_UpdateJobAsync_KeepsEstimate()
    {
        // Arrange
        var existing = CreateJob(JobStatus.Recorded, id: 1);
        existing.EstimatedHours = 5m;
        _jobRepository.GetJobAsync(1).Returns(existing);

        // Act
        await _service.UpdateJobAsync(1, CreateJob(JobStatus.InProgress));

        // Assert
        Assert.Equal(5m, existing.EstimatedHours);
        _estimator.DidNotReceiveWithAnyArgs().Estimate(default, default, default, default);
    }

    [Fact]
    public async Task SeverityChanged_UpdateJobAsync_RecalculatesEstimateWithoutCountingItself()
    {
        // Arrange
        var existing = CreateJob(JobStatus.Recorded, id: 1);   // nyitott munka
        _jobRepository.GetJobAsync(1).Returns(existing);
        _jobRepository.CountOpenJobsAsync().Returns(4);         // ebben ő is benne van
        var update = CreateJob(JobStatus.Recorded);
        update.Severity = 10;
        _estimator.Estimate(JobCategory.Engine, 12, 10, 3).Returns(9.6m);

        // Act
        await _service.UpdateJobAsync(1, update);

        // Assert
        Assert.Equal(9.6m, existing.EstimatedHours);
        _estimator.Received(1).Estimate(JobCategory.Engine, 12, 10, 3);   // 4 - 1 = 3
    }

    // ---------- Hiányzó munka, törlés ----------

    [Fact]
    public async Task MissingJob_UpdateJobAsync_ThrowsEntityNotFoundException()
    {
        _jobRepository.GetJobAsync(99).Returns((Job?)null);

        var caughtException = await Record.ExceptionAsync(() => _service.UpdateJobAsync(99, CreateJob(JobStatus.Recorded)));

        Assert.IsType<EntityNotFoundException>(caughtException);
        await _jobRepository.DidNotReceive().SaveChangesAsync();
    }

    [Fact]
    public async Task ExistingJob_DeleteJobAsync_DeletesAndSaves()
    {
        var existing = CreateJob(JobStatus.Recorded, id: 1);
        _jobRepository.GetJobAsync(1).Returns(existing);

        await _service.DeleteJobAsync(1);

        _jobRepository.Received(1).DeleteJob(existing);
        await _jobRepository.Received(1).SaveChangesAsync();
    }

    [Fact]
    public async Task MissingJob_DeleteJobAsync_ThrowsWithoutDeleting()
    {
        _jobRepository.GetJobAsync(99).Returns((Job?)null);

        var caughtException = await Record.ExceptionAsync(() => _service.DeleteJobAsync(99));

        Assert.IsType<EntityNotFoundException>(caughtException);
        _jobRepository.DidNotReceive().DeleteJob(Arg.Any<Job>());
    }

    // ---------- Segédmetódus ----------

    private static Job CreateJob(JobStatus status, int id = 0)
    {
        return new Job
        {
            Id = id,
            CustomerId = 1,
            LicensePlate = "ABC-123",
            ManufacturingYear = 2014,
            Category = JobCategory.Engine,
            Description = "Motorhiba",
            Severity = 6,
            Status = status,
            RepairLog = status == JobStatus.Completed ? "Kicserélve a vezérműszíj." : null,
        };
    }
}