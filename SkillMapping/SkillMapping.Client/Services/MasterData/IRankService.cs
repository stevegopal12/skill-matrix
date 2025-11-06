using SkillMapping.Client.Services.Generic;
using SkillMapping.Shared.DTOs.MasterData;
using SkillMapping.Shared.DTOs.Paging;
using SkillMapping.Shared.DTOs;

namespace SkillMapping.Client.Services.MasterData
{
    public interface IRankService : IService<RankDTO>
    {
        Task<PagedResult<RankDTO>> GetRanksWithFiltersAsync(RankPageParameters pageParameters);
        Task<RankDTO> GetUserRankAsync(Guid profileId);
    }
}
