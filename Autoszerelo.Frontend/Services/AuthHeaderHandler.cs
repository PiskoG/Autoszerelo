using System.Net.Http.Headers;

namespace Autoszerelo.Frontend.Services;

public class AuthHeaderHandler : DelegatingHandler
{ // a fejlécet ez az osztály teszi oda minden HttpClient-en kimenő kéréshez
    private readonly AuthState _authState;

    public AuthHeaderHandler(AuthState authState)
    {
        _authState = authState;
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        if(request.Headers.Authorization is  null && _authState.EncodedCredentials is not null)
            request.Headers.Authorization = new AuthenticationHeaderValue("Basic", _authState.EncodedCredentials);
            
        return base.SendAsync(request, cancellationToken);
    }
    
    
}