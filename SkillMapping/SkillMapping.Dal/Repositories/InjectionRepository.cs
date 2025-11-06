using SkillMapping.Dal.Repositories.BackgroundJob;
using SkillMapping.Dal.Repositories.EventType;
using SkillMapping.Dal.Repositories.FileManagement;
using SkillMapping.Dal.Repositories.MasterData;
using SkillMapping.Dal.Repositories.Role;
using SkillMapping.Dal.Repositories.User;
using SkillMapping.Dal.Repositories.UserProject;
using SkillMapping.Dal.Repositories.UserRoles;
using SkillMapping.Dal.Repositories.UserSettings;
using SkillMapping.Dal.Repositories.UserTokens;
using SkillMapping.Dal.Repositories.Employee;
using SkillMapping.Dal.Repositories.UserSkillRepo;
using Microsoft.Extensions.DependencyInjection;

namespace SkillMapping.Dal.Repositories
{
    public static class InjectionRepository
    {
        public static void RegisterServices(IServiceCollection services)
        {
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IRoleRepository, RoleRepository>();
            services.AddScoped<IUserRoleRepository, UserRoleRepository>();
            services.AddScoped<IUserTokenRepository, UserTokenRepository>();
            services.AddScoped<IFileManagerRepository, FileManagerRepository>();
            services.AddScoped<IDataAccess, DataAccess>();
            services.AddScoped<IUserSettingRepository, UserSettingRepository>();
            services.AddScoped<IBackgroundJobRepository, BackgroundJobRepository>();

            // MasterData
            services.AddScoped<IJobRepository, JobRepository>();
            services.AddScoped<IMasterDataRepository, MasterDataRepository>();
            services.AddScoped<ISkillRepository, SkillRepository>();
            services.AddScoped<ISkillRequiredRepository, SkillRequiredRepository>();
            services.AddScoped<ICertificationTypeRepository, CertificationTypeRepository>();
            services.AddScoped<ITrainingTypeRepository, TrainingTypeRepository>();
            services.AddScoped<IBadgeRepository, BadgeRepository>();
            services.AddScoped<IQuestRepository, QuestRepository>();
            services.AddScoped<IBadgeQuestRepository, BadgeQuestRepository>();
            services.AddScoped<IRankRepository, RankRepository>();
            // Employee
            services.AddScoped<IEmployeeRepository, EmployeeRepository>();

            // UserSkill
            services.AddScoped<IUserSkillRepository, UserSkillRepository>();

            // UserProject
            services.AddScoped<IUserProjectRepository, UserProjectRepository>();
        }
    }
}
