using Autoszerelo.Api.Data;
using Autoszerelo.Api.Mappers;
using Autoszerelo.Api.Services;
using Autoszerelo.Contracts.Jobs;
using Microsoft.AspNetCore.Mvc;

namespace Autoszerelo.Api.Controllers;


[ApiController]
[Route("[controller]")]
public class JobController : ControllerBase
{
    private readonly IJobService _jobService;
    public JobController(IJobService jobService)
    {
        _jobService = jobService;
    }

    [HttpGet]
    public async Task<ActionResult<GetJobsResponse>> GetJobs()
    {
        var jobs = await _jobService.GetJobsAsync();
        return Ok(new GetJobsResponse { Jobs = jobs.ToDto() });
        
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<JobDto>> GetJob(int id)
    {
        var job = await _jobService.GetJobAsync(id);
        return Ok(job.ToDto());
    }

    [HttpPost]
    public async Task<ActionResult<AddJobResponse>> AddJob(JobRequest request)
    {
        var id = await _jobService.AddJobAsync(request.ToEntity());
        return CreatedAtAction(nameof(GetJob), new {id}, new AddJobResponse { Id = id });
        
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult> UpdateJob(int id, JobRequest request)
    {
        await _jobService.UpdateJobAsync(id, request.ToEntity());
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult> DeleteJob(int id)
    {
        await _jobService.DeleteJobAsync(id);
        return NoContent();
    }
    
    
}