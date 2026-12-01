using Autoszerelo.Api.Models;

namespace Autoszerelo.Api.Services;

public interface IJobService
{
    Task<List<Job>> GetJobsAsync();

    Task<Job> GetJobAsync(int id);

    Task<int> AddJobAsync(Job job);

    Task UpdateJobAsync(int id, Job job);

    Task DeleteJobAsync(int id);
}