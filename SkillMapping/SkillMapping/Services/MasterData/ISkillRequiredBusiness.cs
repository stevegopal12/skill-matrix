using SkillMapping.Dal.Entities;
using SkillMapping.Services.Generic;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.MasterData;
using SkillMapping.Shared.DTOs.Paging;

namespace SkillMapping.Services.MasterData
{
    public interface ISkillRequiredBusiness : IBusiness<SkillRequired, SkillRequiredDTO>
    {
        // List skill by one job
        Task<BaseResponse> GetSkillRequiredByJobAsync(Guid jobId);
        Task<BaseResponse> GetPercentPassedByJobAsync(Guid jobId);
    }
}
