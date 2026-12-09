using Autoszerelo.Frontend;
using Autoszerelo.Frontend.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

var apiBaseUrl = builder.Configuration["ApiBaseUrl"]
                 ?? throw new InvalidOperationException("Az ApiBaseUrl nincs beállítva a wwwroot/appsettings.json-ban.");

//1 alkalmazáson belüül egy belépési pont, mindenki u.a. látja
builder.Services.AddSingleton<AuthState>();

builder.Services.AddScoped(serviceProvider =>
{
    var authHandler = new AuthHeaderHandler(serviceProvider.GetRequiredService<AuthState>())
    {
        InnerHandler = new HttpClientHandler(),
    };
    return new HttpClient(authHandler) { BaseAddress = new Uri(apiBaseUrl) };
});

builder.Services.AddScoped<CustomerApiClient>();
builder.Services.AddScoped<JobApiClient>();
builder.Services.AddScoped<AuthApiClient>();

var host = builder.Build();

// Oldalfrissítés után visszatöltjük a belépést, még mielőtt bármi megjelenne
await host.Services.GetRequiredService<AuthState>().InitializeAsync();

await host.RunAsync();