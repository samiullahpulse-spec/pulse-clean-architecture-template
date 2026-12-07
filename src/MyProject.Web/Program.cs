using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MyProject.Web;
using MyProject.Web.Auth;
using MyProject.Web.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

var apiBaseUrl = builder.Configuration["ApiBaseUrl"]
    ?? throw new InvalidOperationException("Set \"ApiBaseUrl\" in wwwroot/appsettings.json.");

builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();

builder.Services.AddScoped<TokenStore>();
builder.Services.AddScoped<JwtAuthenticationStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<JwtAuthenticationStateProvider>());

// One HttpClient for the API that attaches the bearer token to every request.
builder.Services.AddScoped(sp => new HttpClient(new BearerTokenHandler(sp.GetRequiredService<TokenStore>())
{
    InnerHandler = new HttpClientHandler(),
})
{
    BaseAddress = new Uri(apiBaseUrl),
});
builder.Services.AddScoped<ApiClient>();

await builder.Build().RunAsync();
