using SkillMapping.Client.Services;

namespace SkillMapping.Configuration;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddBrowserTimeProvider(this IServiceCollection services)
        => services.AddTransient<TimeProvider, BrowserTimeProvider>();
}
