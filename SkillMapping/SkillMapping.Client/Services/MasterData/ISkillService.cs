using SkillMapping.Client.Services.Generic;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.MasterData;
using SkillMapping.Shared.DTOs.Paging;

namespace SkillMapping.Client.Services.MasterData
{
    public interface ISkillService : IService<SkillDTO>
    {
        public Task<BaseResponse> GetListSkillByCategoryAsync(Guid categoryId);
    }
}
