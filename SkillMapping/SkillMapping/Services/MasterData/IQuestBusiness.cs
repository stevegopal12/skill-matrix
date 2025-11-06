using SkillMapping.Dal.Entities;
using SkillMapping.Services.Generic;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.MasterData;

namespace SkillMapping.Services.MasterData
{
    public interface IQuestBusiness : IBusiness<Quest, QuestDTO>
    {
        Task<BaseResponse?> GetQuestByBadgeId(Guid badgeId);
    }
}
