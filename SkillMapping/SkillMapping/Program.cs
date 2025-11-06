using SkillMapping.APIs;
using SkillMapping.APIs.InternalAPI;
using SkillMapping.Client;
using SkillMapping.Client.Helper;
using SkillMapping.Client.Services;
using SkillMapping.Client.SharedState;
using SkillMapping.Components;
using SkillMapping.Configuration;
using SkillMapping.Dal;
using SkillMapping.Dal.Entities;
using SkillMapping.Dal.Repositories;
using SkillMapping.Services;
using SkillMapping.Shared.Utilities;
using Blazored.LocalStorage;

using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.IdentityModel.Tokens;
using MudBlazor.Services;
using NLog;
using NLog.Web;
using System.Text;
using LogLevel = Microsoft.Extensions.Logging.LogLevel;

// Early init of NLog to allow startup and exception logging, before host is built
var logger = LogManager.Setup().LoadConfigurationFromFile("nlog.config").GetCurrentClassLogger();

try
{
    logger.Debug("Application starting...");

    var builder = WebApplication.CreateBuilder(args);

    // Add Cors Origin
    var _policyName = "SkillMappingPolicy";
    builder.Services.AddCors(o => o.AddPolicy(_policyName, builder =>
        {
            builder.AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyHeader(); // Ensure PUT is allowed
        }));

    // Add MudBlazor services
    builder.Services.AddMudServices();

    // Add services to the container.
    builder.Services.AddRazorComponents()
        //.AddInteractiveServerComponents()
        .AddInteractiveWebAssemblyComponents();

    builder.Services.AddBlazoredLocalStorage();

    builder.Services.AddCascadingAuthenticationState();
    builder.Services.AddScoped<IdentityUserAccessor>();
    builder.Services.AddScoped<IdentityRedirectManager>();
    builder.Services.AddScoped<AuthenticationStateProvider, PersistingRevalidatingAuthenticationStateProvider>();
    builder.Services.AddAuthorization();

    // Add Status Configuration
    builder.AddStandardServices(_policyName);

    builder.Services.AddSingleton<IAuthorizationMiddlewareResultHandler, BlazorAuthorizationMiddlewareResultHandler>();
    builder.Services.AddScoped<HostingEnvironmentService>();
    builder.Services.AddSingleton<BaseUrlProvider>();
    builder.Services.AddScoped<AppState>();
    builder.Services.AddSingleton<MessageService>();


    builder.Services.AddMemoryCache();

    builder.Services.AddHttpContextAccessor();

    //builder.Services
    //    .AddTransient<CookieHandler>()
    //    .AddScoped(sp => sp
    //    .GetRequiredService<IHttpClientFactory>()
    //    .CreateClient("API"))
    //    .AddHttpClient("API", (provider, client) =>
    //    {
    //        // Get base address
    //        var uri = provider.GetRequiredService<BaseUrlProvider>().BaseUrl;
    //        if (uri != null)
    //        {
    //            client.BaseAddress = new Uri(uri);
    //        }
    //    }).AddHttpMessageHandler<CookieHandler>();
    builder.Services
            .AddTransient<JwtAuthorizationMessageHandler>()
            .AddScoped(sp => sp
            .GetRequiredService<IHttpClientFactory>()
            .CreateClient("API"))
            .AddHttpClient("API", (provider, client) =>
            {
                // Get base address
                var uri = provider.GetRequiredService<BaseUrlProvider>().BaseUrl;
                if (uri != null)
                {
                    client.BaseAddress = new Uri(uri);
                }
            }).AddHttpMessageHandler<JwtAuthorizationMessageHandler>();



    var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
    //builder.Services.AddDbContext<ApplicationDbContext>(options => options.UseNpgsql(connectionString));
    builder.Services.AddDbContextFactory<ApplicationDbContext>(options => 
        options.UseNpgsql(connectionString).ConfigureWarnings(w => w.Ignore(RelationalEventId.PendingModelChangesWarning)));

    // Migrations and Database Setup - can comment out after database is created
    // Temporary build a service provider for running database migrations
    var tempServiceProvider = builder.Services.BuildServiceProvider();

    // Create a scope to get the service provider
    using (var scope = tempServiceProvider.CreateScope())
    {
        var services = scope.ServiceProvider;
        var dbContext = services.GetRequiredService<ApplicationDbContext>();
        dbContext.Database.Migrate();  // This applies pending migrations or creates the database if it does not exist
    }
    // ------------------------------------------------------------------------------------------------------------

    builder.Services.AddDatabaseDeveloperPageExceptionFilter();


    builder.Services.AddIdentityCore<The_User>(options => {
        options.Password.RequiredUniqueChars = Int32.Parse(builder.Configuration["PasswordTerm:RequiredUniqueChars"]);
        options.Password.RequireDigit = bool.Parse(builder.Configuration["PasswordTerm:RequireDigit"]);
        options.Password.RequiredLength = Int32.Parse(builder.Configuration["PasswordTerm:RequiredLength"]);
        options.Password.RequireNonAlphanumeric = bool.Parse(builder.Configuration["PasswordTerm:RequireNonAlphanumeric"]);
        options.Password.RequireUppercase = bool.Parse(builder.Configuration["PasswordTerm:RequireUppercase"]);
        options.Password.RequireLowercase = bool.Parse(builder.Configuration["PasswordTerm:RequireLowercase"]);
        //options.Lockout.MaxFailedAccessAttempts = Int32.Parse(builder.Configuration["Account:MaxFailedAccess"]);

        options.SignIn.RequireConfirmedAccount = true;
    })
        .AddRoles<The_Role>()
        .AddRoleManager<RoleManager<The_Role>>()
        .AddEntityFrameworkStores<ApplicationDbContext>()
        .AddSignInManager()
        .AddDefaultTokenProviders();


    // inject repository
    InjectionRepository.RegisterServices(builder.Services);

    // inject business
    InjectionBusiness.RegisterServices(builder.Services);

    // inject client state
    InjectionClientState.RegisterServices(builder.Services);

    // inject client services
    InjectionClientServices.RegisterServices(builder.Services);

    //Third-party dependency registration
    builder.Services.AddSingleton<IEmailSender<The_User>, IdentityNoOpEmailSender>();
    builder.Services.AddScoped<IClaimsTransformation, UserClaimsTransformation>();

    builder.Services.AddBrowserTimeProvider();
 
    builder.Services.AddLocalization();

    // NLog: Setup NLog for Dependency injection
    builder.Logging.ClearProviders();
    builder.Logging.SetMinimumLevel(LogLevel.Trace);
    builder.Host.UseNLog();
    builder.Services.AddAntiforgery();
    var app = builder.Build();

    // Add Middleware

    app.Use(async (context, next) =>
    {
        if (context.Request.Path.StartsWithSegments($"{Constants.INTERNAL_API}/accoutSetting"))
        {
            if (!AccoutSettingAPI.ValidateTechnicalKey(context))
            {
                context.Response.StatusCode = StatusCodes.Status404NotFound;
                return;
            }
        }
        await next();
    });

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.UseWebAssemblyDebugging();
        app.UseMigrationsEndPoint();

        // Include Swagger if Development
        app.UseSwagger();
        app.UseSwaggerUI();
    }
    else
    {
        app.UseExceptionHandler("/Error", createScopeForErrors: true);
        // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
        app.UseHsts();
    }

    // ENABLE Cors
    app.UseCors(_policyName);

    app.UseRouting();
    // Ensure Authentication & Authorization Middleware Are Registered
    app.UseAuthentication();
    app.UseAuthorization();

    // Register Api authenciate middleware
    //app.UseMiddleware<ApiAuthMiddleware>();

    // Configure Minimal API endpoints
    app.ConfigureApiEndPoint();

    app.UseHttpsRedirection();

    app.UseStaticFiles();
    app.UseAntiforgery();

    app.UseRequestLocalization();

    app.MapRazorComponents<App>()
           .AddInteractiveWebAssemblyRenderMode()
           //.AddInteractiveServerRenderMode()
           .AddAdditionalAssemblies(typeof(SkillMapping.Client._Imports).Assembly);

    // Seeding the database with roles and default user
    using (var scope = app.Services.CreateScope())
    {
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<The_User>>();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<The_Role>>();
        var configuration = scope.ServiceProvider.GetRequiredService<IConfiguration>();

        try
        {
            await IdentityDataSetup.SeedData(userManager, roleManager, configuration);
        }
        catch (Exception ex)
        {
            // Log the error or handle it as needed
            logger.Error("An error occurred while seeding the database: {ErrorMessage}", ex.Message);
        }
    }


    app.Run();
}
catch (Exception ex)
{
    // NLog: catch setup errors
    logger.Error(ex, "Stopped program because of exception");
}
finally
{
    // Ensure to flush and stop internal timers/threads before application-exit (Avoid segmentation fault on Linux)
    NLog.LogManager.Shutdown();
}