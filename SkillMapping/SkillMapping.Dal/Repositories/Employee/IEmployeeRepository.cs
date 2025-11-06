using SkillMapping.Dal.Entities;
using SkillMapping.Dal.Entities.Paging;
using SkillMapping.Repository.Generic;
using SkillMapping.Shared.DTOs.Paging;

namespace SkillMapping.Dal.Repositories.Employee
{
    public interface IEmployeeRepository : IRepository<The_User>
    {
        Task<IEnumerable<The_User>> GetAllWithProfilesAsync();
        Task<The_User?> GetByIdWithProfileAsync(Guid id);
        Task<SkillMapping.Dal.Entities.Paging.PagedResult<The_User>> GetAllPagingWithProfilesAsync(int pageNumber, int pageSize, bool? isDeleted = null);
        Task<SkillMapping.Dal.Entities.Paging.PagedResult<The_User>> GetAllPagingWithProfilesAsync(int pageNumber, int pageSize, string? search);
        Task<SkillMapping.Dal.Entities.Paging.PagedResult<The_User>> FilterEmployeesAsync(
            string? username = null, 
            Guid? departmentId = null, 
            Guid? skillId = null, 
            int pageNumber = 1, 
            int pageSize = 10);
        Task<IEnumerable<The_User>> GetAllExceptDeletedAsync();
        Task<The_User?> GetByIdExceptDeletedAsync(Guid id);
        Task<bool> DeleteExceptDeletedAsync(Guid id);
        Task<SkillMapping.Dal.Entities.Paging.PagedResult<The_User>> GetAllPagingExceptDeletedAsync(int pageNumber, int pageSize);
        Task<bool> DeleteAsync(Guid id);
        Task<SkillMapping.Dal.Entities.Paging.PagedResult<The_User>> GetAllPagingAsync(PageParameters pageParameters);
        Task<IEnumerable<The_User>> GetAllIncludingDeletedAsync();
        Task<bool> RestoreAsync(Guid id);
    }
}
