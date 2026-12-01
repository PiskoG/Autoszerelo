namespace Autoszerelo.Contracts.Jobs;

public class GetJobsResponse
{
    public List<JobDto> Jobs { get; set; } = new();
}