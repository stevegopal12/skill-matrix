using SkillMapping.Dal.Entities;
using SkillMapping.Dal.Repositories.Employee;
using SkillMapping.Dal.Repositories.MasterData;
using SkillMapping.Services.CurrentUsers;
using SkillMapping.Services.Generic;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.MasterData;
using SkillMapping.Shared.Enums;
using Microsoft.Graph.Models;
using System.Transactions;

namespace SkillMapping.Services.MasterData
{
    public class BadgeQuestBusiness : Business<BadgeQuest, BadgeQuestDTO>, IBadgeQuestBusiness
    {

        private readonly IBadgeQuestRepository _badgeQuestRepository;
        private readonly IQuestRepository _questRepository;
        private readonly IEmployeeRepository _employeeRepository;
        private readonly IBadgeRepository _badgeRepository;
        private readonly IRankRepository _rankRepository;
        private readonly IMasterDataRepository _masterDataRepository;
        public BadgeQuestBusiness(IBadgeQuestRepository badgeQuestRepository,IMasterDataRepository aGMasterDataRepository,IRankRepository rankRepository, IBadgeRepository badgeRepository ,IQuestRepository questRepository, IEmployeeRepository employeeRepository, ICurrentUserBusiness currentUserBusiness, ILogger<JobBusiness> logger)
            : base(badgeQuestRepository, currentUserBusiness, logger)
        {
            _badgeQuestRepository = badgeQuestRepository;
            _questRepository = questRepository;
            _employeeRepository = employeeRepository;
            _badgeRepository = badgeRepository;
            _rankRepository = rankRepository;
            _masterDataRepository = aGMasterDataRepository;
        }
        /// <summary>
        /// Temp Data to testing when implement Autheticate i will remove this condition
        /// </summary>
        /// <param name="badgeId"></param>
        /// <returns></returns>
        public async Task<BaseResponse> EncrollBadgeRequest(Guid badgeId)
        {
            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
            try
            {
                The_User user;
                // TODO: Remove this condition when implement Autheticate
                // Temp Data to testing when implement Autheticate i will remove this condition
                if (_currentUser.GetCurrentUserId() != null)
                {
                    Guid currentUser = Guid.Parse(_currentUser.GetCurrentUserId());
                    user = await _employeeRepository.GetByIdWithProfileAsync(currentUser);
                }
                else
                {
                    user = null;
                }
                user = await _employeeRepository.GetByIdWithProfileAsync(Guid.Parse("1d198f41-1eee-4bee-9654-f7d97f0b935f"));
                var alreadyEnrolled = await _badgeQuestRepository
                       .AnyAsync(bq => bq.Quest.BadgeId == badgeId && bq.UserProfileId == user.UserProfile.Id);

                if (alreadyEnrolled == true)
                {
                    return BadRequestResponse("Already enrolled");
                }

                List<Quest> quests = await _questRepository.GetAllQuestByBadgeIdAsync(badgeId);
                List<BadgeQuest> badgeQuests = new List<BadgeQuest>();
                IEnumerable<SkillMapping.Dal.Entities.MasterData> skillLevels = await _masterDataRepository.FindAsync(x => x.Type == (int)MasterDataType.SkillLevel);

                foreach (var quest in quests)
                {
                    BadgeQuestDTO badgeQuest = new BadgeQuestDTO();
                    badgeQuest.QuestId = quest.Id;
                    badgeQuest.BadgeId = quest.BadgeId;
                    if (user != null) {
                        badgeQuest.UserProfileId = user.UserProfile.Id;

                    }
                    var matchedSkill = user.UserProfile.UserSkills
                                       .FirstOrDefault(us => us.SkillId == quest.SkillId
                                                          && us.Status == RequestStatus.Approved);
                    if (matchedSkill != null)
                    {
                        //TODO UPDATE 
                        bool matchSkillResult = CheckQuestPassedAsync(skillLevels, quest.SkillLevelId, matchedSkill.SkillLevelId);
                        badgeQuest.Passed = matchSkillResult;
                    }
                    var entity = _entityConverter.ToEntity(badgeQuest);
                    badgeQuests.Add(entity);
                }
                await _badgeQuestRepository.InsertManyAsync(badgeQuests);
                // === CHECK BADGES COMPLETION ===

                if (badgeQuests.All(bq => bq.Passed))
                {

                    var badge = await _badgeRepository.GetByIdAsync(badgeQuests[0].BadgeId);
                    if (badge == null)
                        return null;


                    var rank = await _rankRepository.GetByUserProfileIdAsync(user.UserProfile.Id);
                    if (rank == null)
                    {
                        rank = new Rank
                        {
                            UserProfileId = user.UserProfile.Id,
                            TotalBadgePassed = 1,
                            TotalPoint = badge.Point,
                        };
                        await _rankRepository.AddAsync(rank);
                    }
                    else
                    {
                        rank.TotalBadgePassed += 1;
                        rank.TotalPoint += badge.Point;

                        await _rankRepository.UpdateAsync(rank);
                    }
                }
                scope.Complete();
                return SuccessResponse();
            }
            catch (Exception ex) { 
                return CatchErrorResponse(ex);
            }
        }
        public bool CheckQuestPassedAsync(IEnumerable<SkillMapping.Dal.Entities.MasterData> skillLevels, Guid questSkillLevelId, Guid userSkillLevelId)
        {
            var questLevel = skillLevels.FirstOrDefault(md => md.Id == questSkillLevelId && md.Type == (int)MasterDataType.SkillLevel);

            var userLevel = skillLevels.FirstOrDefault(md => md.Id == userSkillLevelId && md.Type == (int)MasterDataType.SkillLevel);

            if (questLevel == null || userLevel == null)
                return false;

            return userLevel.DisplayOrder >= questLevel.DisplayOrder;
        }
        public async Task<BaseResponse> GetUserBadgesWithCompletionAsync(Guid userProfileId)
        {
            try
            {
                var userBadges = await _badgeQuestRepository.GetUserBadgesWithCompletionAsync(userProfileId);
                return SuccessResponse(userBadges);
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex);
            }
        }
    }
}
