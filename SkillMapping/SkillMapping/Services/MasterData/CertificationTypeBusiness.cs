using SkillMapping.Dal.Entities;
using SkillMapping.Dal.Repositories.MasterData;
using SkillMapping.Services.CurrentUsers;
using SkillMapping.Services.Generic;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.MasterData;
using SkillMapping.Shared.Utilities;

namespace SkillMapping.Services.MasterData
{
    public class CertificationTypeBusiness : Business<CertificationType, CertificationTypeDTO>, ICertificationTypeBusiness
    {
        private readonly ICertificationTypeRepository _certificationTypeRepository;
        public CertificationTypeBusiness(ICertificationTypeRepository certificationTypeRepository,ICurrentUserBusiness currentUserBusiness, ILogger<SkillBusiness> logger)
               : base(certificationTypeRepository, currentUserBusiness, logger)
        {
            _certificationTypeRepository = certificationTypeRepository;
        }
        protected override async Task<BaseResponse?> ValidateForCreateAsync(CertificationTypeDTO dto)
        {

            var exists = await _certificationTypeRepository.AnyAsync(
                x =>
                     x.Name.ToLower() == dto.Name.ToLower() &&
                     x.IsDeleted != true
            );
            if (exists)
                return BadRequestResponse("CertificationType" + Constants.DUPLICATE_DATA);
            var existsButSoftDeleted = await _certificationTypeRepository.AnyAsync(
              x =>
                   x.Name.ToLower() == dto.Name.ToLower() &&
                   x.IsDeleted == true
            );
            if (existsButSoftDeleted)
                return BadRequestResponse("CertificationType" + Constants.DUPLICATE_DATA + "_InSoftDeleted");
            return null; // valid

        }

        protected override async Task<BaseResponse?> ValidateForUpdateAsync(CertificationTypeDTO dto, CertificationType existing)
        {

            var exists = await _certificationTypeRepository.AnyAsync(
             x =>
                  x.Name.ToLower() == dto.Name.ToLower() &&
                  x.IsDeleted != true
            );
            if (exists)
                return BadRequestResponse("CertificationType" + Constants.DUPLICATE_DATA);
            var existsButSoftDeleted = await _certificationTypeRepository.AnyAsync(
              x =>
                   x.Name.ToLower() == dto.Name.ToLower() &&
                   x.IsDeleted == true
            );
            if (existsButSoftDeleted)
                return BadRequestResponse("CertificationType" + Constants.DUPLICATE_DATA + "_InSoftDeleted");
            return null; // valid
        }
    }
}
