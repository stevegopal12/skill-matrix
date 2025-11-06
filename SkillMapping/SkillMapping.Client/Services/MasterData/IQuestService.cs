using SkillMapping.Client.Services.Generic;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.MasterData;

namespace SkillMapping.Client.Services.MasterData
{
    public interface IQuestService : IService<QuestDTO>
    {
        Task<List<QuestDTO>?> GetQuestByBadgeIdAsync(Guid badgeId);
    }
}
