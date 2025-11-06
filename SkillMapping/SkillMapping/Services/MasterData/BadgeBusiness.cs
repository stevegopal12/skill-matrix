using SkillMapping.Dal.Entities;
using SkillMapping.Dal.Repositories.MasterData;
using SkillMapping.Services.CurrentUsers;
using SkillMapping.Services.Generic;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.MasterData;
using SkillMapping.Shared.Utilities;

namespace SkillMapping.Services.MasterData
{
    public class BadgeBusiness : Business<Badge, BadgeDTO>, IBadgeBusiness
    {

        private readonly IBadgeRepository _badgeRepository;


        public BadgeBusiness(IBadgeRepository badgeRepository, ICurrentUserBusiness currentUserBusiness, ILogger<BadgeBusiness> logger)
            : base(badgeRepository, currentUserBusiness, logger)
        {
            _badgeRepository = badgeRepository;
        }
        protected override async Task<BaseResponse?> ValidateForCreateAsync(BadgeDTO dto)
        {

            // Check duplicate Name 
            var exists = await _badgeRepository.AnyAsync(
                x =>
                     x.Name.ToLower() == dto.Name.ToLower() &&
                     x.IsDeleted != true
            );
            if (exists)
                return BadRequestResponse("Badge" + Constants.DUPLICATE_DATA);
            var existsButSoftDeleted = await _badgeRepository.AnyAsync(
              x =>
                   x.Name.ToLower() == dto.Name.ToLower() &&
                   x.IsDeleted == true
          );
            if (existsButSoftDeleted)
                return BadRequestResponse("Badge" + Constants.DUPLICATE_DATA + "_InSoftDeleted");
            return null; // valid

        }

        protected override async Task<BaseResponse?> ValidateForUpdateAsync(BadgeDTO dto, Badge existing)
        {

            // Check duplicate Name 
            var exists = await _badgeRepository.AnyAsync(
                x =>
                     x.Name.ToLower() == dto.Name.ToLower() &&
                     x.Id != dto.Id &&
                     x.IsDeleted != true
            );
            if (exists)
                return BadRequestResponse("Skill" + Constants.DUPLICATE_DATA);
            var existsButSoftDeleted = await _badgeRepository.AnyAsync(
                x =>
                     x.Name.ToLower() == dto.Name.ToLower() &&
                     x.IsDeleted == true
            );
            if (existsButSoftDeleted)
                return BadRequestResponse("Skill" + Constants.DUPLICATE_DATA + "_InSoftDeleted");
            return null; // valid
        }
    }
}
