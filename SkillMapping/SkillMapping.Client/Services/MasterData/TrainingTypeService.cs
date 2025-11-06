using SkillMapping.Client.Services.Generic;
using SkillMapping.Shared.DTOs.MasterData;
using Microsoft.AspNetCore.Components;

namespace SkillMapping.Client.Services.MasterData
{
    public class TrainingTypeService : Service<TrainingTypeDTO>, ITrainingTypeService
    {
        public TrainingTypeService(IHttpClientFactory httpClientFactory, NavigationManager navigationManager)
        : base(httpClientFactory, navigationManager, "training-types")
        {
        }

    }
}
