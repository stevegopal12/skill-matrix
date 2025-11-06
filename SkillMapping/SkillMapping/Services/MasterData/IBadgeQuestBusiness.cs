using SkillMapping.Dal.Entities;
using SkillMapping.Services.Generic;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.MasterData;

namespace SkillMapping.Services.MasterData
{
    public interface IBadgeQuestBusiness : IBusiness<BadgeQuest, BadgeQuestDTO>
    {
        Task<BaseResponse> EncrollBadgeRequest (Guid badgeId);
        Task<BaseResponse> GetUserBadgesWithCompletionAsync(Guid userProfileId);
    }
}
