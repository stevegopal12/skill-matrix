using SkillMapping.Services.BackgroundJob;
using SkillMapping.Services.CurrentUsers;
using SkillMapping.Services.Employee;
using SkillMapping.Services.FileManagers;
using SkillMapping.Services.Mail;
using SkillMapping.Services.MailGraph;
using SkillMapping.Services.MasterData;
using SkillMapping.Services.Role;
using SkillMapping.Services.Simulator;
using SkillMapping.Services.User;
using SkillMapping.Services.UserProject;
using SkillMapping.Services.UserSettings;
using SkillMapping.Services.UserSkillService;

namespace SkillMapping.Services
{
    public static class InjectionBusiness
    {
        public static void RegisterServices(IServiceCollection services)
        {
            services.AddScoped<ICurrentUserBusiness, CurrentUserBusiness>();
            services.AddScoped<IUserBusiness, UserBusiness>();
            services.AddScoped<IRoleBusiness, RoleBusiness>();
            services.AddScoped<IMailBusiness, MailBusiness>();

            services.AddScoped<IFileManagerBusiness, FileManagerBusiness>();
            services.AddScoped<ISimulatorBusiness, SimulatorBusiness>();
            services.AddScoped<IUserSettingBusiness, UserSettingBusiness>();
            // mail services
            services.AddScoped<IMailGraphService, MailGraphService>();

            // Background Job
            services.AddSingleton<IBackgroundTaskQueue, BackgroundTaskQueue>();
            services.AddHostedService<QueuedHostedService>();

            // Master Data
            services.AddScoped<IJobBusiness, JobBusiness>();
            services.AddScoped<IProjectBusiness, ProjectBusiness>();
            services.AddScoped<IMasterDataBusiness, MasterDataBusiness>();
            services.AddScoped<ISkillRequiredBusiness, SkillRequiredBusiness>();
            services.AddScoped<ISkillBusiness, SkillBusiness>();
            services.AddScoped<ITrainingTypeBusiness,TrainingTypeBusiness>();
            services.AddScoped<ICertificationTypeBusiness,CertificationTypeBusiness>();
            services.AddScoped<IBadgeBusiness, BadgeBusiness>();
            services.AddScoped<IQuestBusiness, QuestBusiness>();
            services.AddScoped<IBadgeQuestBusiness, BadgeQuestBusiness>();
            services.AddScoped<IRankBusiness, RankBusiness>();
            // Employee
            services.AddScoped<IEmployeeBusiness, EmployeeBusiness>();

            // UserSkill
            services.AddScoped<IUserSkillBusiness, UserSkillBusiness>();

            // UserProject
            services.AddScoped<IUserProjectBusiness, UserProjectBusiness>();
        }
    }
}
