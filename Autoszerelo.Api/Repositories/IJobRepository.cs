using Autoszerelo.Api.Models;

namespace Autoszerelo.Api.Repositories;

public interface IJobRepository
{
    Task<List<Job>> GetJobsAsync();
    Task<Job?> GetJobAsync(int id);
    Task<int> CountOpenJobsAsync();
    void AddJob(Job job);
    void DeleteJob(Job job);
    Task SaveChangesAsync();
}