using SkillMapping.Client.Services.Auth;
using SkillMapping.Client.Services.Employee;
using SkillMapping.Client.Services.Generic;
using SkillMapping.Client.Services.Mail;
using SkillMapping.Client.Services.MasterData;
using SkillMapping.Client.Services.UserProject;
using SkillMapping.Client.Services.UserSetting;
using SkillMapping.Client.Services.UserSkill;

namespace SkillMapping.Client.Services
{

    public static class InjectionClientServices
    {
        public static void RegisterServices(IServiceCollection services)
        {
            //services.AddScoped<IService, Service>();
            services.AddScoped<IMailService, MailService>();
            services.AddScoped<IFileService, FileService>();
            services.AddScoped<IUserSettingService, UserSettingService>();
            services.AddScoped<IUserSkillService, UserSkillService>();
            services.AddScoped<IAuthService, AuthService>();
            // Master Data
            services.AddScoped<IJobService, JobService>();
            services.AddScoped<IProjectService, ProjectService>();
            services.AddScoped<IBadgeService, BadgeService>();
            services.AddScoped<IQuestService, QuestService>();
            services.AddScoped<IBadgeQuestService, BadgeQuestService>();
            services.AddScoped<IMasterDataService, MasterDataService>();
            services.AddScoped<ISkillService, SkillService>();
            services.AddScoped<ISkillRequiredService, SkillRequiredService>();
            services.AddScoped<IRankService, RankService>();
            services.AddScoped<IEmployeeService, EmployeeService>();
            services.AddScoped<IUserSkillService, UserSkillService>();
            services.AddScoped<IUserProjectService, UserProjectService>();
            services.AddScoped<ITrainingTypeService, TrainingTypeService>();
            services.AddScoped<ICertificationTypeService, CertificationTypeService>();
            services.AddScoped<IRankService, RankService>();
        }
    }

}
