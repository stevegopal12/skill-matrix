using SkillMapping.Dal.Entities;
using SkillMapping.Repository.Generic;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;


namespace SkillMapping.Dal.Repositories.Role
{
    public class RoleRepository : Repository<The_Role>, IRoleRepository
    {
        private readonly RoleManager<The_Role> _roleManager;

        public RoleRepository(ApplicationDbContext dbContext, RoleManager<The_Role> roleManager) : base(dbContext)
        {
            _roleManager = roleManager;
        }

        public async Task<bool> CheckRoleExistAsync(string roleName)
        {
            return await _roleManager.Roles.AnyAsync(x => x.DeletedBy == null && x.Name == roleName);
        }
        public async Task<Guid?> GetRoleIdByName(string roleName)
        {
            var role = await _dbContext.Roles.FirstOrDefaultAsync(x => x.Name == roleName && x.DeletedBy == null);

            if (role == null)
            {
                return null;
            }

            return role.Id;
           
        }
        //public async Task<PagedResult<The_Role>> GetPageAsync(RoleGetPageInput input)
        //{
        //    var query = _roleManager.Roles.AsNoTracking().Where(x => x.DeletedDate != null);
        //    if (!string.IsNullOrWhiteSpace(input.Name))
        //    {
        //        query.Where(x => x.Name.Contains(input.Name));
        //    }

        //    var totalCount = await query.CountAsync();
        //    var result = await query
        //        .Skip((input.PageNumber - 1) * input.PageSize)
        //        .Take(input.PageSize)
        //        .ToListAsync();

        //    return new PagedResult<The_Role>()
        //    {
        //        TotalItems = totalCount,
        //        Items = result
        //    };
        //}

    }
}
