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
    public class MasterDataBusiness : Business<SkillMapping.Dal.Entities.MasterData, MasterDataDTO>, IMasterDataBusiness
    {
        private readonly IMasterDataRepository _aGMasterDataRepository;

        public MasterDataBusiness(IMasterDataRepository aGMasterDataRepository, ICurrentUserBusiness currentUserBusiness, ILogger<MasterDataBusiness> logger) 
            : base(aGMasterDataRepository, currentUserBusiness, logger)
        {
            _aGMasterDataRepository = aGMasterDataRepository;
        }

        protected override async Task<BaseResponse?> ValidateForCreateAsync(MasterDataDTO dto)
        {
            var valueExists = await _aGMasterDataRepository.AnyAsync(j =>
                j.Type == dto.Type &&
                j.DisplayValue.ToLower().Trim() == dto.DisplayValue.ToLower().Trim() &&
                j.IsDeleted != true);

            if (valueExists)
                return BadRequestResponse($"{dto.DisplayValue}{Constants.DUPLICATE_DATA}");

            var orderExists = await _aGMasterDataRepository.AnyAsync(j =>
                j.Type == dto.Type &&
                j.DisplayOrder == dto.DisplayOrder &&
                j.IsDeleted != true);

            if (orderExists)
                return BadRequestResponse($"DisplayOrder {dto.DisplayOrder}{Constants.DUPLICATE_DATA}");

            return null;
        }

        protected override async Task<BaseResponse?> ValidateForUpdateAsync(MasterDataDTO dto, SkillMapping.Dal.Entities.MasterData existing)
        {
            var valueExists = await _aGMasterDataRepository.AnyAsync(j =>
                j.Type == dto.Type &&
                j.DisplayValue.ToLower().Trim() == dto.DisplayValue.ToLower().Trim() &&
                j.Id != dto.Id &&
                j.IsDeleted != true);

            if (valueExists)
                return BadRequestResponse($"{dto.DisplayValue}{Constants.DUPLICATE_DATA}");

            var orderExists = await _aGMasterDataRepository.AnyAsync(j =>
                j.Type == dto.Type &&
                j.DisplayOrder == dto.DisplayOrder &&
                j.Id != dto.Id &&
                j.IsDeleted != true);

            if (orderExists)
                return BadRequestResponse($"DisplayOrder {dto.DisplayOrder}{Constants.DUPLICATE_DATA}");

            return null;
        }


        protected override Func<IQueryable<SkillMapping.Dal.Entities.MasterData>, IOrderedQueryable<SkillMapping.Dal.Entities.MasterData>> GetOrderByExpression()
        {
            return q => q.OrderByDescending(v => v.Id);
        }

        // Implement specific methods for MasterData
        public async Task<BaseResponse> GetByTypeAsync(int type)
        {
            try
            {
                var entities = await _aGMasterDataRepository.FindAsync(x => x.Type == type && x.IsDeleted != true && x.IsActive);
                return SuccessResponse(entities);
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex);
            }
        }


    }
}
