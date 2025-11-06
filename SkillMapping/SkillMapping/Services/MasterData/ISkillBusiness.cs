using SkillMapping.Dal.Entities;
using SkillMapping.Services.Generic;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.MasterData;
using SkillMapping.Shared.DTOs.Paging;

namespace SkillMapping.Services.MasterData
{
    public interface ISkillBusiness : IBusiness<Skill, SkillDTO>
    {
        Task<BaseResponse> GetListSkillByCategoriesAsync(Guid categoryId);
    }
}
