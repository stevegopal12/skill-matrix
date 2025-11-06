using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.Roles;

namespace SkillMapping.Services.Role
{
    public interface IRoleBusiness
    {
        //Task<BaseResponse> GetPageAsync(RoleGetPageInput input);
        Task<BaseResponse> GetAllAsync();
        Task<BaseResponse> GetByIdAsync(Guid id);
        Task<BaseResponse> CreateAsync(RoleDTO input);
        Task<BaseResponse> UpdateAsync(RoleDTO input);
        Task<BaseResponse> DeleteAsync(Guid id);
    }
}
