using Autoszerelo.Api.Data;
using Autoszerelo.Api.Models;
using Autoszerelo.Contracts.Enums;
using Microsoft.EntityFrameworkCore;

namespace Autoszerelo.Api.Repositories;

public class JobRepository : IJobRepository
{
    private readonly AppDbContext _dbContext;

    public JobRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }   
    
    public Task<List<Job>> GetJobsAsync()
    {
        return _dbContext.Jobs.AsNoTracking()
            .Include(job => job.Customer)
            .OrderByDescending(job => job.Id)
            .ToListAsync();
    }

    public Task<Job?> GetJobAsync(int id)
    {
        return _dbContext.Jobs.Include(job => job.Customer)
            .FirstOrDefaultAsync(job => job.Id == id);
    }

    public Task<int> CountOpenJobsAsync()
    {
        return _dbContext.Jobs.AsNoTracking()
            .CountAsync(job => job.Status != JobStatus.Completed);
    }

    public void AddJob(Job job)
    {
        _dbContext.Jobs.Add(job);
    }

    public void DeleteJob(Job job)
    {
        _dbContext.Jobs.Remove(job);
    }

    public Task SaveChangesAsync()
    {
        return _dbContext.SaveChangesAsync();
    }
}