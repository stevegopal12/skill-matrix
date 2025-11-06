using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.Employees;
using SkillMapping.Shared.DTOs.Paging;
using System;
using System.Threading.Tasks;

namespace SkillMapping.Services.Employee
{
    public interface IEmployeeBusiness
    {
        Task<BaseResponse> GetAllAsync();
        Task<BaseResponse> GetByIdAsync(Guid id);
        Task<BaseResponse> CreateAsync(EmployeeDTO employeeDto);
        Task<BaseResponse> UpdateAsync(EmployeeDTO employeeDto);
        Task<BaseResponse> DeleteAsync(Guid id);
        Task<BaseResponse> GetAllPagingAsync(PageParameters pageParameters);
        
        // Profile related
        Task<BaseResponse> GetAllWithProfilesAsync();
        Task<BaseResponse> GetWithProfileByIdAsync(Guid id);
        Task<BaseResponse> GetAllPagingWithProfilesAsync(PageParameters pageParameters, bool? isDeleted = null);
        
        // Search and filter
        Task<BaseResponse> FilterEmployeesAsync(EmployeeFilterDTO filter);
        Task<BaseResponse> GetUserMatchRequirementByJob(Guid jobId, bool notMatch = false);
        Task<BaseResponse> GetAllUsersByJobAsync(Guid jobId);
        // Soft delete operations
        Task<BaseResponse> GetAllExceptDeletedAsync();
        Task<BaseResponse> GetByIdExceptDeletedAsync(Guid id);
        Task<BaseResponse> DeleteExceptDeletedAsync(Guid id);
        Task<BaseResponse> GetAllPagingExceptDeletedAsync(PageParameters pageParameters);
        Task<BaseResponse> GetAllIncludingDeletedAsync();
        Task<BaseResponse> RestoreAsync(Guid id);
    }
}
