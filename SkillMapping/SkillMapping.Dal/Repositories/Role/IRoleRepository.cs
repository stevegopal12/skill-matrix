using SkillMapping.Dal.Entities;
using SkillMapping.Repository.Generic;

namespace SkillMapping.Dal.Repositories.Role
{
    public interface IRoleRepository : IRepository<The_Role>
    {
        //Task<PagedResult<The_Role>> GetPageAsync(RoleGetPageInput input);
        Task<bool> CheckRoleExistAsync(string roleName);
        Task<Guid?> GetRoleIdByName(string roleName);
    }
}
