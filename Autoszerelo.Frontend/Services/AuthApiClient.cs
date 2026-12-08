using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using Autoszerelo.Contracts.Auth;

namespace Autoszerelo.Frontend.Services;

public class AuthApiClient
{
    private readonly HttpClient _httpClient;
    private readonly AuthState _authState;

    public AuthApiClient(HttpClient httpClient, AuthState authState)
    {
        _httpClient = httpClient;
        _authState = authState;
    }

    public async Task<bool> LoginAsync(string username, string pw)
    {
        // "felhasznalo:jelszo" → Base64
        var encoded = Convert.ToBase64String(
            Encoding.UTF8.GetBytes(username + ":" + pw));

        using var req = new HttpRequestMessage(HttpMethod.Get, "Auth/me");
        req.Headers.Authorization = new AuthenticationHeaderValue("Basic", encoded);
        
        using var response = await _httpClient.SendAsync(req);

        if (response.StatusCode == HttpStatusCode.Unauthorized)
            return false;
        await ApiErrorHandler.EnsureSuccessAsync(response);

        var currentUser = await response.Content.ReadFromJsonAsync<CurrentUserResponse>();
        await _authState.LoginAsync(currentUser!.Username, encoded);
        return true;


    }

    public Task LogOutAsync()
    {
        return _authState.LogOutAsync();
    }
}