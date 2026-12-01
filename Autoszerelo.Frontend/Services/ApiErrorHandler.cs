using System.Net.Http.Json;
using System.Text.Json;

namespace Autoszerelo.Frontend.Services;


public class ApiException(string message) : Exception(message)
{
    
}
public static class ApiErrorHandler
{
    public static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }
        ProblemResponse? problem = null;
        try
        {
            problem = await response.Content.ReadFromJsonAsync<ProblemResponse>();
        }
        catch (JsonException)
        {
        }
        catch (NotSupportedException)
        {
        }

        string message;

        if (problem != null && problem.Errors != null && problem.Errors.Count > 0)
        {
            var allMessages = new List<string>();
            foreach (var fieldMessages in problem.Errors.Values)
            {
                allMessages.AddRange(fieldMessages);
            }

            message = string.Join(" ", allMessages);
        }
        else if (problem != null && problem.Detail != null)
        {
            message = problem.Detail;
        }
        else if (problem != null && problem.Title != null)
        {
            message = problem.Title;
        }
        else
        {
            message = "Hiba történt (" + (int)response.StatusCode + ").";
        }
        throw new ApiException(message);
    }

    private sealed class ProblemResponse
    {
        public string? Title { get; set; }
        public string? Detail { get; set; }
        public Dictionary<string, string[]> Errors { get; set; }
    }
}