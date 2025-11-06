namespace SkillMapping.Client.SharedState
{
    public class InjectionClientState
    {
        public static void RegisterServices(IServiceCollection services)
        {
            services.AddScoped<UploadFileStateService>();
            services.AddScoped<UploadFileState>();
            services.AddScoped<JobStateService>();
            services.AddScoped<ProjectStateService>();
            services.AddScoped<SkillLevelStateService>();
            services.AddScoped<SkillStateService>();
            services.AddScoped<BadgeStateService>();
            services.AddScoped<DepartmentStateService>();
            services.AddScoped<CategoryStateService>();
            services.AddScoped<MasterDataStateService>();
        }
    }
}
