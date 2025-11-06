using SkillMapping.Dal.Entities;
using SkillMapping.Dal.Repositories.MasterData;
using SkillMapping.Services.CurrentUsers;
using SkillMapping.Services.Generic;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.MasterData;
using SkillMapping.Shared.DTOs.Paging;
using SkillMapping.Shared.Enums;
using SkillMapping.Shared.Utilities;
using System.Linq.Expressions;

namespace SkillMapping.Services.MasterData
{
    public class SkillBusiness : Business<Skill, SkillDTO>, ISkillBusiness
    {
        private readonly ISkillRepository _skillRepository;
        private readonly IMasterDataRepository _aGMasterDataRepository;

        public SkillBusiness(ISkillRepository skillRepository, IMasterDataRepository aGMasterDataRepository, ICurrentUserBusiness currentUserBusiness, ILogger<SkillBusiness> logger)
            : base(skillRepository, currentUserBusiness, logger)
        {
            _skillRepository = skillRepository;
            _aGMasterDataRepository = aGMasterDataRepository;
        }

        public override async Task<BaseResponse> UpdateAsync(SkillDTO dto)
        {
            try
            {
                // Get ID from DTO using reflection
                if (dto.SkillId == Guid.Empty)
                    return BadRequestResponse("Skill" + Constants.NOT_FOUND_DATA);

                var existing = await _repository.GetByIdAsync(dto.SkillId);
                if (existing == null)
                    return NotFoundResponse("Skill" + Constants.NOT_FOUND_DATA);


                // Validation logic can be overridden in derived classes
                var validationResult = await ValidateForUpdateAsync(dto, existing);
                if (validationResult != null)
                    return validationResult;

                existing = _entityConverter.ToEntity(dto, existing);
                await _repository.UpdateAsync(existing);

                return SuccessResponse(Constants.SUCCESS_UPDATE);
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex);
            }
        }


        protected override async Task<BaseResponse?> ValidateForCreateAsync(SkillDTO dto)
        {
 
                // Check Category
                var category = await _aGMasterDataRepository
                    .FindAsync(x => x.Type == (int)MasterDataType.Category && x.Id == dto.CategoryId && x.IsDeleted != true);

                if (!category.Any())
                    return NotFoundResponse("Category" + Constants.NOT_FOUND_DATA);

                // Check duplicate SkillName same Category
                var exists = await _skillRepository.AnyAsync(
                    x =>
                         x.SkillName.ToLower() == dto.SkillName.ToLower() &&
                         x.IsDeleted != true
                );
                if (exists)
                    return BadRequestResponse("Skill" + Constants.DUPLICATE_DATA);
                var existsButSoftDeleted = await _skillRepository.AnyAsync(
                  x =>
                       x.SkillName.ToLower() == dto.SkillName.ToLower() &&
                       x.IsDeleted == true
              );
                if (existsButSoftDeleted)
                    return BadRequestResponse("Skill" + Constants.DUPLICATE_DATA + "_InSoftDeleted");
                return null; // valid

        }

        protected override async Task<BaseResponse?> ValidateForUpdateAsync(SkillDTO dto, Skill existing)
        {
          
            // Check Category
            var category = await _aGMasterDataRepository
                .FindAsync(x => x.Type == (int)MasterDataType.Category && x.Id == dto.CategoryId && x.IsDeleted != true);

            if (!category.Any())
                return NotFoundResponse("Category" + Constants.NOT_FOUND_DATA);

            // Check duplicate SkillName same Category
            var exists = await _skillRepository.AnyAsync(
                x => 
                     x.SkillName.ToLower() == dto.SkillName.ToLower() &&
                     x.SkillId != dto.SkillId &&
                     x.IsDeleted != true
            );
            if (exists)
                return BadRequestResponse("Skill" + Constants.DUPLICATE_DATA);
            var existsButSoftDeleted = await _skillRepository.AnyAsync(
                x => 
                     x.SkillName.ToLower() == dto.SkillName.ToLower() &&
                     x.IsDeleted == true
            );
            if (existsButSoftDeleted)
                return BadRequestResponse("Skill" + Constants.DUPLICATE_DATA+"_InSoftDeleted");
            return null; // valid
        }
        protected override Expression<Func<Skill, bool>>? GetBaseFilterExpression(PageParameters pageParameters)
        {
            try
            {
                // Category filter
                if (!string.IsNullOrWhiteSpace(pageParameters.Search))
                {
                    if (Guid.TryParse(pageParameters.Search, out Guid categoryId))
                    {
                        return x => x.CategoryId == categoryId;
                    }
                }

                return null;
            }
            catch (Exception ex) {
                _logger.LogError(ex, "Error in GetBaseFilterExpression for Skill");
                return null;
            }
        }

        public async Task<BaseResponse> GetListSkillByCategoriesAsync(Guid categoryId)
        {
            try
            {
              
                var category = await _aGMasterDataRepository
                    .FindAsync(x => x.Id == categoryId && x.IsDeleted != true);

                var categoryEntity = category.FirstOrDefault();
                if (categoryEntity == null)
                {
                    return NotFoundResponse("Category"+Constants.NOT_FOUND_DATA);
                }

                // Query skill + include category 
                var skills = await _skillRepository.GetWithIncludeAsync(
                    x => x.CategoryId == categoryId && x.IsDeleted != true,
                    nameof(Skill.Category)
                );
                return SuccessResponse(skills);
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex);
            }

        }


    }
}
