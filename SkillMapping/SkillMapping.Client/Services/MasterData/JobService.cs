using SkillMapping.Client.Services.Generic;
using SkillMapping.Shared.DTOs.MasterData;
using SkillMapping.Shared.DTOs.Paging;
using SkillMapping.Shared.Utilities;
using Microsoft.AspNetCore.Components;

namespace SkillMapping.Client.Services.MasterData
{
    public class JobService: Service<JobDTO>,IJobService
    {
        public JobService(IHttpClientFactory httpClientFactory, NavigationManager navigationManager)
        : base(httpClientFactory, navigationManager, "job")
        {
        }


    }
}
