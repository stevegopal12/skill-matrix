using SkillMapping.Client.Services.Generic;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.MasterData;

namespace SkillMapping.Client.Services.MasterData
{
    public interface IBadgeQuestService : IService<BadgeQuestDTO>
    {
        Task<BaseResponse> EnrollBadgeRequestAsync(Guid badgeId);
        Task<List<UserBadgeDTO>> GetUserBadgesWithCompletionAsync(Guid userProfileId);
    }
}
