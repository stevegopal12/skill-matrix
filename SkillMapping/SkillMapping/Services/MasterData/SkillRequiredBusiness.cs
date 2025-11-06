using SkillMapping.Dal.Entities;
using SkillMapping.Dal.Repositories.MasterData;
using SkillMapping.Services.CurrentUsers;
using SkillMapping.Services.Generic;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.MasterData;
using SkillMapping.Shared.DTOs.Paging;
using SkillMapping.Shared.Utilities;


namespace SkillMapping.Services.MasterData
{
    public class SkillRequiredBusiness : Business<SkillRequired, SkillRequiredDTO>, ISkillRequiredBusiness
    {

        private readonly ISkillRequiredRepository _skillRequiredRepository;

        public SkillRequiredBusiness(
                            ISkillRequiredRepository skillRequiredRepository,
                            ICurrentUserBusiness currentUserBusiness,
                            ILogger<SkillRequiredBusiness> logger)
        : base(skillRequiredRepository, currentUserBusiness, logger)
        {

            _skillRequiredRepository = skillRequiredRepository;


        }
        protected override async Task<BaseResponse?> ValidateForCreateAsync(SkillRequiredDTO dto)
        {
            // 1. If it's the same Job and the same Skill but has a same required status, then the level has already been set; otherwise, reject.
            // 2. If it's a different Job, then add freely.
            var existing = await _skillRequiredRepository
                       .FindAsync(x => x.JobId == dto.JobId
                                    && x.SkillId == dto.SkillId
                                    && x.IsHighestAchieved == dto.IsHighestAchieved);
            var deleted = existing.FirstOrDefault(x => x.IsDeleted == true);
            if (deleted != null)
            {

                return BadRequestResponse("IsDeleted"+Constants.DUPLICATE_DATA);
            }

            var active = existing.FirstOrDefault(x => x.IsDeleted != true);
            if (active != null)
            {
                return BadRequestResponse($"This Job already has a Skill with {(dto.IsHighestAchieved ? "Highest Achieved" : "Minimum Required")} level."
                                          + Constants.DUPLICATE_DATA);
            }



            return null; // valid 
        }
        protected override async Task<BaseResponse?> ValidateForUpdateAsync(SkillRequiredDTO dto, SkillRequired existing)
        {

            var existingByQuery = await _skillRequiredRepository
                     .FindAsync(x => x.JobId == dto.JobId
                                  && x.SkillId == dto.SkillId
                                  && x.IsHighestAchieved == dto.IsHighestAchieved);
            var deleted = existingByQuery.FirstOrDefault(x => x.IsDeleted == true);
            if (deleted != null)
            {

                return BadRequestResponse("IsDeleted" + Constants.DUPLICATE_DATA);
            }

            return null; // valid

        }
        public async Task<BaseResponse> GetSkillRequiredByJobAsync(Guid jobId)
        {
            try
            {
                var list = await _skillRequiredRepository.GetWithIncludeAsync(
                              x => x.JobId == jobId && x.IsDeleted != true,
                              "Skill", "RequiredLevel","Job");

                return SuccessResponse(list);
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex);
            }
        }

        public async Task<BaseResponse> GetPercentPassedByJobAsync(Guid jobId)
        {
            try
            {
                var result = await _skillRequiredRepository.GetPercentPassedByJobAsync(jobId);

                return SuccessResponse(result);
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex);
            }
        }
    }
}
