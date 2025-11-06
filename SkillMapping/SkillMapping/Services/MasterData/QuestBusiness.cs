using SkillMapping.Dal.Entities;
using SkillMapping.Dal.Repositories.MasterData;
using SkillMapping.Helpers;
using SkillMapping.Services.CurrentUsers;
using SkillMapping.Services.Generic;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.MasterData;
using SkillMapping.Shared.DTOs.Paging;
using SkillMapping.Shared.Utilities;
using System.Linq.Expressions;

namespace SkillMapping.Services.MasterData
{
    public class QuestBusiness : Business<Quest, QuestDTO>, IQuestBusiness
    {
        private readonly IQuestRepository _questRepository;

        public QuestBusiness(
            IQuestRepository questRepository,
            ICurrentUserBusiness currentUserBusiness,
            ILogger<QuestBusiness> logger)
            : base(questRepository, currentUserBusiness, logger)
        {
            _questRepository = questRepository;
        }
        public async Task<BaseResponse?> GetQuestByBadgeId(Guid badgeId)
        {
            try
            {
                // Check if quest with same BadgeId, SkillId, and SkillLevelId already exists
                var exists = await _questRepository.GetAllQuestByBadgeIdAsync(badgeId);

                if (exists == null)
                {
                    return BadRequestResponse("Quest" + Constants.NOT_FOUND_DATA);
                }
                return SuccessResponse(exists);
            }
            catch (Exception ex) {
                return CatchErrorResponse(ex);
            }
        }

        protected override async Task<BaseResponse?> ValidateForCreateAsync(QuestDTO dto)
        {
            // Check if quest with same BadgeId, SkillId, and SkillLevelId already exists (not deleted)
            var activeExists = await _questRepository.AnyAsync(q => 
                q.BadgeId == dto.BadgeId && 
                q.SkillId == dto.SkillId && 
                q.IsDeleted != true);

            if (activeExists)
            {
                return BadRequestResponse("Quest with the same Badge and Skill already exists." + Constants.DUPLICATE_DATA);
            }

            // Check if quest with same BadgeId, SkillId, and SkillLevelId exists but is soft deleted
            var deletedExists = await _questRepository.AnyAsync(q => 
                q.BadgeId == dto.BadgeId && 
                q.SkillId == dto.SkillId && 
                q.IsDeleted == true);

            if (deletedExists)
            {
                return BadRequestResponse("A soft-deleted Quest with the same Badge and Skill already exists. Please rollback the existing record instead of creating a new one." + Constants.DUPLICATE_DATA);
            }

            return null;
        }

        protected override async Task<BaseResponse?> ValidateForUpdateAsync(QuestDTO dto, Quest existing)
        {
            // Check if quest with same BadgeId, SkillId already exists (not deleted) and is not the current record
            var activeExists = await _questRepository.AnyAsync(q => 
                q.BadgeId == dto.BadgeId && 
                q.SkillId == dto.SkillId && 
                q.Id != dto.Id &&
                q.IsDeleted != true);

            if (activeExists)
            {
                return BadRequestResponse("Quest with the same Badge and Skill already exists." + Constants.DUPLICATE_DATA);
            }

            // Check if quest with same BadgeId, SkillId exists but is soft deleted and is not the current record
            var deletedExists = await _questRepository.AnyAsync(q => 
                q.BadgeId == dto.BadgeId && 
                q.SkillId == dto.SkillId && 
                q.Id != dto.Id &&
                q.IsDeleted == true);

            if (deletedExists)
            {
                return BadRequestResponse("A soft-deleted Quest with the same Badge and Skill already exists. Please rollback the existing record instead of updating this one." + Constants.DUPLICATE_DATA);
            }

            return null;
        }
    }
}
