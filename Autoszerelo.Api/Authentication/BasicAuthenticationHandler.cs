using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text;
using System.Text.Encodings.Web;
using Autoszerelo.Api.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;

namespace Autoszerelo.Api.Authentication;

public class BasicAuthenticationHandler : AuthenticationHandler<AuthenticationSchemeOptions>
{
    public const string SchemeName ="Basic";
    private readonly IAuthService _authService; 
    //Futás közben a handler pontosan az AuthService-t kapja meg. A Program.cs: builder.Services
    //.AddScoped<IAuthService, AuthService>(); -> dependency inversion
    
    public BasicAuthenticationHandler(
        IOptionsMonitor<AuthenticationSchemeOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        IAuthService authService)
        : base(options, logger, encoder)
    {
        _authService = authService;
    }

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        //fejléc??
        var fejlecText = Request.Headers.Authorization.ToString();
        if(string.IsNullOrEmpty(fejlecText))
            return AuthenticateResult.NoResult();
        // "Basic ..." formátum??
        if(!AuthenticationHeaderValue.TryParse(fejlecText, out var header) ||
           !string.Equals(SchemeName, header.Scheme, StringComparison.OrdinalIgnoreCase)
           || string.IsNullOrEmpty(header.Parameter))
            return AuthenticateResult.Fail("Érvénytelen Auth fejléc.");

        // itt Base64 dekódolás: "felhasz:pw"
        string decoded;
        try
        {
            decoded = Encoding.UTF8.GetString(Convert.FromBase64String(header.Parameter));
        }
        catch (FormatException)
        {
            return AuthenticateResult.Fail("Érvénytelen Base64 kódolás");
        }

        var separatorIndex = decoded.IndexOf(':');
        if (separatorIndex < 0)
            return AuthenticateResult.Fail("Hiányzik a ':' a felhasznév és pw között");

        var username = decoded.Substring(0, separatorIndex);
        var passw = decoded.Substring(separatorIndex + 1);
        
        // db-ben van?
        var user = await _authService.ValidateCredentialsAsync(username, passw);
        if (user is null)
            return AuthenticateResult.Fail("hibás felhasznév v. jelszó");
        
        //sikeres login
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.UserName)
        };
        var identity = new ClaimsIdentity(claims, SchemeName);
        var principal = new ClaimsPrincipal(identity);
        var ticket = new AuthenticationTicket(principal, SchemeName);
        return AuthenticateResult.Success(ticket);

    /* 3 fajta kimenetel: nincs fejléc          -> NoResult (mert a kérés névtelen)
                      van fejléc, de hibás  -> fail
                      Van és helyes         -> success
    illetve a a 401-es válaszhoz nem küldünk WWW-Authenticate fejlécet. 
    Ha küldenénk, a böngésző egy saját, szürke felugró belépőablakot
     dobhatna fel a bejelentkező oldal helyett.
    */
        
    }
    
}