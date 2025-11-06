using SkillMapping.Client.Services.Generic;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.MasterData;
using SkillMapping.Shared.DTOs.Paging;

namespace SkillMapping.Client.Services.MasterData
{
    public interface IMasterDataService : IService<MasterDataDTO>
    {
        Task<List<MasterDataDTO>> GetAllByTypeAsync(int type);
    }
}
