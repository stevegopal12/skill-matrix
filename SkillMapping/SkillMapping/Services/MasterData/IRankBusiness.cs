using SkillMapping.Dal.Entities;
using SkillMapping.Services.Generic;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.MasterData;
using SkillMapping.Shared.DTOs.Paging;

namespace SkillMapping.Services.MasterData
{
    public interface IRankBusiness : IBusiness<Rank, RankDTO>
    {
        Task<BaseResponse> GetRanksWithFiltersAsync(RankPageParameters pageParameters);
        Task<BaseResponse> GetUserRankAsync(Guid profileId);
        Task<BaseResponse> GetAllUserRankPagingAsync(PageParameters pageParameters);
    }
}
