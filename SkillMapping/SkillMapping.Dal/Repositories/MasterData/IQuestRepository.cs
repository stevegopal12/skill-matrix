using SkillMapping.Dal.Entities;
using SkillMapping.Repository.Generic;

namespace SkillMapping.Dal.Repositories.MasterData
{
    public interface IQuestRepository : IRepository<Quest>
    {
        Task<List<Quest>> GetAllQuestByBadgeIdAsync(Guid jobId);
    }
}
