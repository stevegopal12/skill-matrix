using SkillMapping.Dal.Entities;
using SkillMapping.Repository.Generic;
using SkillMapping.Shared.DTOs.MasterData;
using SkillMapping.Shared.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkillMapping.Dal.Repositories.MasterData
{
    public class BadgeQuestRepository : Repository<BadgeQuest>, IBadgeQuestRepository
    {
        public BadgeQuestRepository(ApplicationDbContext context) : base(context)
        {
        }
      

        public async Task<List<UserBadgeDTO>> GetUserBadgesWithCompletionAsync(Guid userProfileId)
        {
            var userBadges = await _dbContext.BadgeQuests
                .Where(bq => bq.UserProfileId == userProfileId && bq.IsDeleted != true)
                .Include(bq => bq.Quest)
                    .ThenInclude(q => q.Badge)
                .Include(bq => bq.Quest)
                    .ThenInclude(q => q.Skill)
                .Include(bq => bq.Quest)
                    .ThenInclude(q => q.SkillLevel)
                .GroupBy(bq => bq.Quest.BadgeId)
                .Select(g => new UserBadgeDTO
                {
                    BadgeId = g.Key,
                    BadgeName = g.First().Quest.Badge.Name,
                    BadgeDescription = g.First().Quest.Badge.Description,
                    BadgeSubDescription = g.First().Quest.Badge.SubDescription,
                    BadgeImgPath = g.First().Quest.Badge.ImgPath,
                    BadgePoint = g.First().Quest.Badge.Point,
                    UserProfileId = userProfileId,
                    TotalQuests = g.Count(),
                    PassedQuests = g.Count(bq => bq.Passed),
                    CompletionPercentage = g.Count() > 0 ? (int)Math.Round((double)g.Count(bq => bq.Passed) / g.Count() * 100) : 0,
                    IsCompleted = g.All(bq => bq.Passed),
                    EnrolledDate = g.Min(bq => bq.CreatedDate),
                    CompletedDate = g.All(bq => bq.Passed) ? g.Max(bq => bq.ModifiedDate) : null,
                    Quests = g.Select(bq => new UserQuestDTO
                    {
                        QuestId = bq.QuestId,
                        SkillName = bq.Quest.Skill.SkillName,
                        SkillLevelName = bq.Quest.SkillLevel.DisplayValue,
                        Passed = bq.Passed,
                    }).ToList()
                })
                .ToListAsync();

            return userBadges;
        }
        public async Task<IEnumerable<BadgeQuest>> GetByUserProfileWithQuestAsync(Guid userProfileId)
        {
            return await _dbContext.BadgeQuests
                .Include(bq => bq.Quest)
                .Where(bq => bq.UserProfileId == userProfileId)
                .ToListAsync();
        }

    }
}
