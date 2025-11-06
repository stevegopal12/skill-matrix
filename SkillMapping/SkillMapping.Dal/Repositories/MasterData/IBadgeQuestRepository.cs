using SkillMapping.Dal.Entities;
using SkillMapping.Repository.Generic;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.MasterData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkillMapping.Dal.Repositories.MasterData
{
    public interface IBadgeQuestRepository : IRepository<BadgeQuest>
    {

        Task<List<UserBadgeDTO>> GetUserBadgesWithCompletionAsync(Guid userProfileId);
        Task<IEnumerable<BadgeQuest>> GetByUserProfileWithQuestAsync(Guid userProfileId);
    }
}
