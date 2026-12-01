using System.Net.Http.Json;
using Autoszerelo.Contracts.Jobs;

namespace Autoszerelo.Frontend.Services;

public class JobApiClient(HttpClient httpclient)
{
    public async Task<List<JobDto>> GetJobsAsync()
    {
        var response = await httpclient.GetFromJsonAsync<GetJobsResponse>("Job");
        return response?.Jobs ?? new List<JobDto>();
    }

    public async Task<int> AddJobAsync(JobRequest request)
    {
        using var response = await httpclient.PostAsJsonAsync("Job", request);
        await ApiErrorHandler.EnsureSuccessAsync(response);
        var result = await response.Content.ReadFromJsonAsync<AddJobResponse>();
        return result!.Id;
    }

    public async Task UpdateJobAsync(int id, JobRequest request)
    {
        using var response = await httpclient.PutAsJsonAsync($"Job/{id}", request);
        await ApiErrorHandler.EnsureSuccessAsync(response);
    }

    public async Task DeleteJobAsync(int id)
    {
        using var response = await httpclient.DeleteAsync($"Job/{id}");
        await ApiErrorHandler.EnsureSuccessAsync(response);
    }
}