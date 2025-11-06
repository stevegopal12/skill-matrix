
using SkillMapping.APIs.ExternalAPI;
using SkillMapping.APIs.InternalAPI;
using SkillMapping.Endpoints.ExternalAPI;

namespace SkillMapping.APIs;

public static class Index
{
    public static void ConfigureApiEndPoint(this WebApplication app)
    {
        var configuration = app.Services.GetRequiredService<IConfiguration>();
        var accoutSettingAPI = new AccoutSettingAPI(app);

        // Init External API
        var pingAPI = new PingAPI(app);
        
        // Init NoAuth API
        var noAuthAPI = new NoAuthAPI(app);

        // Init Upload API 
        var uploadAPI = new UploadAPI(app);

        // Init Internal API
        var userAPI = new UserAPI(app);
        //var profileAPI = new UserAPI(app);
        var mailAPI = new MailAPI(app);
        var userSettingAPI = new UserSettingAPI(app);
        var jobAPI = new JobAPI(app);
        var projectAPI = new ProjectAPI(app);
        var aGMasterDataAPI = new MasterDataAPI(app);
        var employeeAPI = new EmployeeAPI(app);
        var skillAPI = new SkillAPI(app);
        var SkillRequiredAPI = new SkillRequiredAPI(app);
        var userSkillAPI = new UserSkillAPI(app);
        var trainingTypeAPI = new TrainingTypeAPI(app);
        var certificationTypeAPI = new CertificationTypeAPI(app);
        var userProjectAPI = new UserProjectAPI(app);
        var badgeAPI = new BadgeAPI(app);
        var questAPI = new QuestAPI(app);
        var badgeQuestAPI = new BadgeQuestAPI(app);
        var rankAPI = new RankAPI(app);
    }
}
