using SkillMapping.Dal.Entities;
using SkillMapping.Dal.Repositories.Role;
using SkillMapping.Services.CurrentUsers;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.Roles;
using SkillMapping.Shared.Utilities;
using System.Data;

namespace SkillMapping.Services.Role
{
    public class RoleBusiness : BaseBusiness, IRoleBusiness
    {
        private readonly IRoleRepository _roleRepository;
        private ILogger<RoleBusiness> _logger;
        public RoleBusiness(IRoleRepository roleRepository, ICurrentUserBusiness currentUserBusiness, ILogger<RoleBusiness> logger) : base(currentUserBusiness, logger)
        {
            _roleRepository = roleRepository;
            _logger = logger;
        }

        private The_Role DtoToEntity(RoleDTO input, The_Role? roleEntity = null)
        {
            if (roleEntity == null)
            {
                roleEntity = new The_Role();
            }

            roleEntity.Name = input.Name;
            roleEntity.NormalizedName = input.Name.ToUpper();
            roleEntity.ModifiedBy = Guid.Parse(_currentUser.GetCurrentUserId());
            roleEntity.ModifiedDate = DateTimeOffset.Now.UtcDateTime;

            return roleEntity;
        }

        private RoleDTO EntityToDto(The_Role item) {
            return new RoleDTO()
            {
                Id = item.Id,
                Name = item.Name,
                ModifiedDate = item.ModifiedDate != null ? item.ModifiedDate.GetValueOrDefault() : item.CreatedDate,
            };
        }

        public async Task<BaseResponse> CreateAsync(RoleDTO input)
        {
            var isExist = await _roleRepository.CheckRoleExistAsync(input.Name);
            if (isExist)
                return BadRequestResponse("roleName" + Constants.DUPLICATE_DATA);

            var role = DtoToEntity(input);
            role.CreatedDate = DateTimeOffset.Now.UtcDateTime;
            role.CreatedBy = Guid.Parse(_currentUser.GetCurrentUserId());

            await _roleRepository.AddAsync(role);

            return SuccessResponse();
        }

        public async Task<BaseResponse> UpdateAsync(RoleDTO input)
        {
            var roleNameExist = await _roleRepository.CheckRoleExistAsync(input.Name);

            if (roleNameExist)
                return BadRequestResponse("roleName" + Constants.DUPLICATE_DATA);

            var findRole = await _roleRepository.GetByIdAsync(input.Id);

            if (findRole == null)
                return NotFoundResponse("roleId" + Constants.NOT_FOUND_DATA);

            var role = DtoToEntity(input, findRole);
            await _roleRepository.UpdateAsync(role);

            return SuccessResponse();
        }

        public async Task<BaseResponse> DeleteAsync(Guid id)
        {
            var role = await _roleRepository.GetByIdAsync(id);

            if (role == null)
                return NotFoundResponse("id" + Constants.NOT_FOUND_DATA);

            role.ModifiedBy = Guid.Parse(_currentUser.GetCurrentUserId());
            role.ModifiedDate = DateTimeOffset.Now.UtcDateTime;
            role.DeletedBy = Guid.Parse(_currentUser.GetCurrentUserId());
            role.DeletedDate = DateTimeOffset.Now.UtcDateTime;

            await _roleRepository.UpdateAsync(role);

            return SuccessResponse();
        }

        public async Task<BaseResponse> GetByIdAsync(Guid id)
        {
            var role = await _roleRepository.GetByIdAsync(id);

            if (role == null)
                return NotFoundResponse("role" + Constants.NOT_FOUND_DATA);

            var result = EntityToDto(role);
            return SuccessResponse(result);
        }

        public async Task<BaseResponse> GetAllAsync()
        {
            var response = await _roleRepository.GetAllAsync();
            var result = response.Select(EntityToDto).ToList();
            return SuccessResponse(result);
        }

        //public async Task<BaseResponse> GetPageAsync(RoleGetPageInput input)
        //{
        //    var response = await _roleRepository.GetPageAsync(input);

        //    var items = response.Items.Select(role => new RoleDTO()
        //    {
        //        Id = role.Id,
        //        Name = role.Name,
        //        ModifiedDate = role.ModifiedDate.GetValueOrDefault(),
        //    }).ToList();

        //    var result = new PagedResult<RoleDTO>()
        //    {
        //        TotalItems = response.TotalItems,
        //        Items = items
        //    };

        //    //return SuccessResponse(result);
        //    return new BaseResponse();
        //}

    }
}
