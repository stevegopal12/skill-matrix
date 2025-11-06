using SkillMapping.Client;
using SkillMapping.Client.Helper;
using SkillMapping.Client.Services;
using SkillMapping.Client.SharedState;

using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

// Add MudBlazor services
builder.Services.AddMudServices();

builder.Services.AddLocalization();
builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<AuthenticationStateProvider, JwtAuthenticationStateProvider>();
builder.Services.AddScoped<JwtAuthenticationStateProvider>();

//builder.Services.AddSingleton<AuthenticationStateProvider, PersistentAuthenticationStateProvider>();
builder.Services.AddScoped<HostingEnvironmentService>();

// inject client state
InjectionClientState.RegisterServices(builder.Services);

// inject client services
InjectionClientServices.RegisterServices(builder.Services);

//builder.Services
//    .AddTransient<CookieHandler>()
//    .AddScoped(sp => sp.GetRequiredService<IHttpClientFactory>().CreateClient("API"))
//    .AddHttpClient("API", client => client.BaseAddress = new Uri(builder.HostEnvironment.BaseAddress))
//    .AddHttpMessageHandler<CookieHandler>();
//JwtAuthorizationMessageHandler
builder.Services
    .AddTransient<JwtAuthorizationMessageHandler>()
    .AddScoped(sp => sp.GetRequiredService<IHttpClientFactory>().CreateClient("API"))
    .AddHttpClient("API", client => client.BaseAddress = new Uri(builder.HostEnvironment.BaseAddress))
    .AddHttpMessageHandler<JwtAuthorizationMessageHandler>();
await builder.Build().RunAsync();
