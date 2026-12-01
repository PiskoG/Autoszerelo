using Autoszerelo.Api.Exceptions;
using Autoszerelo.Api.Models;
using Autoszerelo.Api.Repositories;
using Autoszerelo.Contracts.Enums;

namespace Autoszerelo.Api.Services;

public class JobService : IJobService
{
    private const int MinManufacturingYear = 1950;

    private readonly IJobRepository _jobRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IWorkHourEstimator _estimator;
    private readonly TimeProvider _timeProvider;

    public JobService(
        IJobRepository jobRepository,
        ICustomerRepository customerRepository,
        IWorkHourEstimator estimator,
        TimeProvider timeProvider)
    {
        ArgumentNullException.ThrowIfNull(jobRepository);
        ArgumentNullException.ThrowIfNull(customerRepository);
        ArgumentNullException.ThrowIfNull(estimator);
        ArgumentNullException.ThrowIfNull(timeProvider);

        _jobRepository = jobRepository;
        _customerRepository = customerRepository;
        _estimator = estimator;
        _timeProvider = timeProvider;
    }

    public Task<List<Job>> GetJobsAsync()
    {
        return _jobRepository.GetJobsAsync();
    }

    public Task<Job> GetJobAsync(int id)
    {
        return GetRequiredJobAsync(id);
    }

    public async Task<int> AddJobAsync(Job job)
    {
        ArgumentNullException.ThrowIfNull(job);

        if (await _customerRepository.GetCustomerAsync(job.CustomerId) is null)
        {
            throw new BusinessRuleException($"A(z) {job.CustomerId} ügyfélszámú ügyfél nem létezik.");
        }

        var carAge = GetCarAge(job.ManufacturingYear);
        var openJobCount = await _jobRepository.CountOpenJobsAsync();

        job.Status = JobStatus.Recorded;
        job.EstimatedHours = _estimator.Estimate(job.Category, carAge, job.Severity, openJobCount);

        _jobRepository.AddJob(job);
        await _jobRepository.SaveChangesAsync();
        return job.Id;
    }

    public async Task UpdateJobAsync(int id, Job job)
    {
        ArgumentNullException.ThrowIfNull(job);

        var existing = await GetRequiredJobAsync(id);
        var originalStatus = existing.Status;

        ValidateStatusChange(originalStatus, job.Status);
        if (job.Status == JobStatus.Completed && string.IsNullOrWhiteSpace(job.RepairLog))
        {
            throw new BusinessRuleException("Befejezett állapothoz ki kell tölteni a javítási naplót.");
        }

        var estimateInputsChanged = existing.Category != job.Category
                                    || existing.ManufacturingYear != job.ManufacturingYear
                                    || existing.Severity != job.Severity;

        existing.LicensePlate = job.LicensePlate;
        existing.ManufacturingYear = job.ManufacturingYear;
        existing.Category = job.Category;
        existing.Description = job.Description;
        existing.Severity = job.Severity;
        existing.RepairLog = job.RepairLog;
        existing.Status = job.Status;

        if (estimateInputsChanged)
        {
            var carAge = GetCarAge(existing.ManufacturingYear);
            var otherOpenJobs = await _jobRepository.CountOpenJobsAsync()
                                - (originalStatus != JobStatus.Completed ? 1 : 0);
            existing.EstimatedHours = _estimator.Estimate(
                existing.Category, carAge, existing.Severity, otherOpenJobs);
        }

        await _jobRepository.SaveChangesAsync();
    }

    public async Task DeleteJobAsync(int id)
    {
        var job = await GetRequiredJobAsync(id);
        _jobRepository.DeleteJob(job);
        await _jobRepository.SaveChangesAsync();
    }

    private static void ValidateStatusChange(JobStatus current, JobStatus requested)
    {
        if (requested != current && requested != current + 1)
        {
            throw new BusinessRuleException(
                $"Az állapot nem változhat erről: {current}, erre: {requested}. Csak egy lépés előre engedélyezett.");
        }
    }

    private int GetCarAge(int manufacturingYear)
    {
        var currentYear = _timeProvider.GetUtcNow().Year;
        if (manufacturingYear < MinManufacturingYear || manufacturingYear > currentYear)
        {
            throw new BusinessRuleException(
                $"A gyártási év {MinManufacturingYear} és {currentYear} között lehet.");
        }

        return currentYear - manufacturingYear;
    }

    private async Task<Job> GetRequiredJobAsync(int id)
    {
        var job = await _jobRepository.GetJobAsync(id);
        if (job is null)
        {
            throw new EntityNotFoundException($"Job with Id '{id}' does not exist");
        }

        return job;
    }
}