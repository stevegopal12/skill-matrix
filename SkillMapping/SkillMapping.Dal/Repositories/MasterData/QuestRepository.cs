using SkillMapping.Dal;
using SkillMapping.Dal.Entities;
using SkillMapping.Repository.Generic;
using Microsoft.EntityFrameworkCore;

namespace SkillMapping.Dal.Repositories.MasterData
{
    public class QuestRepository : Repository<Quest>, IQuestRepository
    {
        public QuestRepository(ApplicationDbContext context) : base(context)
        {
        }

        public async Task<List<Quest>> GetAllQuestByBadgeIdAsync(Guid badgeId)
        {
            try
            {
                List<Quest> list = await _dbContext.Quests.Include(q => q.Badge)
                                                          .Include(q => q.Skill)
                                                          .Include(q => q.SkillLevel)
                                                          .Where(x => x.BadgeId == badgeId).ToListAsync();

                return list;
            }
            catch (Exception ex) {
                throw;
            }
        }
    }
}
