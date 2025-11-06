using SkillMapping.Dal.Entities;
using SkillMapping.Services.Generic;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.MasterData;
using SkillMapping.Shared.DTOs.Paging;
using System.Threading.Tasks;

namespace SkillMapping.Services.MasterData
{
    public interface IMasterDataBusiness : IBusiness<SkillMapping.Dal.Entities.MasterData, MasterDataDTO>
    {
        Task<BaseResponse> GetByTypeAsync(int type);
    }
}
