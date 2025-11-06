using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.Employees;
using SkillMapping.Shared.DTOs.Paging;
using SkillMapping.Client.Services.Generic;

namespace SkillMapping.Client.Services.Employee
{
    public interface IEmployeeService : IService<EmployeeDTO>
    {
        Task<BaseResponse> GetAllWithProfilesAsync();
        Task<BaseResponse> GetWithProfileByIdAsync(Guid id);
        Task<BaseResponse> GetAllPagingWithProfilesAsync(PageParameters pageParameters);
        Task<PagedResult<EmployeeDTO>> GetAllPagingWithProfilesAsync(int pageNumber, int pageSize, bool? isDeleted = null);
        Task<PagedResult<EmployeeDTO>> FilterEmployeesAsync(EmployeeFilterDTO filter);
        Task<BaseResponse> GetAllIncludingDeletedAsync();
        Task<BaseResponse> RestoreAsync(Guid id);
        Task<List<EmployeeDTO>> GetUserMatchRequirementByJob(Guid jobId, bool notMatch = false);
        Task<List<EmployeeDTO>> GetAllEmployeeeSkillByJobAsync(Guid jobId);
    }
}
