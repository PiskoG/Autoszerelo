using Microsoft.JSInterop;

namespace Autoszerelo.Frontend.Services;

public class AuthState
{
    private const string UsernameKey="auth.username";
    private const string CredentialsKey="auth.credentials";

    private readonly IJSRuntime _jsRuntime;

    public AuthState(IJSRuntime js)
    {
        _jsRuntime = js;
    }
    public string? Username { get; private set; }
    public string? EncodedCredentials { get; private set; }
    public bool IsLoggedIn => EncodedCredentials is not null;

    //f5-spamre
    public async Task InitializeAsync()
    {
        Username = await _jsRuntime.InvokeAsync<string?>("sessionStorage.getItem", UsernameKey);
        EncodedCredentials = await _jsRuntime.InvokeAsync<string?>("sessionStorage.getItem", CredentialsKey);
        
    }

    public async Task LoginAsync(string username, string encodedCredentials)
    {
        await _jsRuntime.InvokeVoidAsync("sessionStorage.setItem", UsernameKey, username);
        await _jsRuntime.InvokeVoidAsync("sessionStorage.setItem", CredentialsKey, encodedCredentials);

        Username = username;
        EncodedCredentials = encodedCredentials;
    }
    
    public async Task LogOutAsync()
    {
        Username = null;
        EncodedCredentials = null;
        await _jsRuntime.InvokeVoidAsync("sessionStorage.removeItem", UsernameKey);
        await _jsRuntime.InvokeVoidAsync("sessionStorage.removeItem", CredentialsKey);
    }


}