using SkillMapping.Client.Services.Generic;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.MasterData;
using SkillMapping.Shared.DTOs.Paging;

namespace SkillMapping.Client.Services.MasterData
{
    public interface ISkillRequiredService : IService<SkillRequiredDTO>
    {
        public Task<IEnumerable<SkillRequiredDTO>> GetSkillRequiredByJobAsync(Guid jobId);
        public Task<ProjectReadinessScoreDTO> GetPercentPassedByJobAsync(Guid jobId);
    }
}
