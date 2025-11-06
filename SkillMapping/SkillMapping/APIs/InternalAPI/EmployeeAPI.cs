using SkillMapping.Configuration;
using SkillMapping.Services.Employee;
using SkillMapping.Services.UserSkillService;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.Employees;
using SkillMapping.Shared.DTOs.Paging;
using SkillMapping.Shared.Utilities;
using Microsoft.AspNetCore.Mvc;

namespace SkillMapping.APIs.InternalAPI
{
    public class EmployeeAPI
    {
        public EmployeeAPI(WebApplication app)
        {
            var routeBuilder = app.MapGroup($"{Constants.INTERNAL_API}/employees");
            //.WithMetadata(new ApiAuthorizeAttribute());

            // GET all employees
            routeBuilder.MapGet("/", GetAllAsync);

            // GET employee by id
            routeBuilder.MapGet("/{id:guid}", GetByIdAsync);

            // CREATE new employee
            routeBuilder.MapPost("/", CreateAsync);

            // UPDATE existing employee
            routeBuilder.MapPut("/{id:guid}", UpdateAsync);

            // DELETE employee by id
            routeBuilder.MapDelete("/{id:guid}", DeleteAsync);

            // Paging employees
            routeBuilder.MapGet("/paging", GetAllPagingAsync);

            // GET employees with profiles
            routeBuilder.MapGet("/with-profiles", GetAllWithProfilesAsync);

            // GET employee with profile by id
            routeBuilder.MapGet("/with-profile/{id:guid}", GetWithProfileByIdAsync);

            // Paging employees with profiles
            routeBuilder.MapGet("/paging/with-profiles", GetAllPagingWithProfilesAsync);

            // Search employees with pagination for Select2 (must be before specific search routes)
            routeBuilder.MapGet("/search", SearchEmployeesAsync);


            // Filter employees with multiple criteria
            routeBuilder.MapPost("/filter", FilterEmployeesAsync);

            routeBuilder.MapGet("/by-job/{jobId:guid}", GetSkillRequiredByJobAsync);
            routeBuilder.MapGet("/by-job/get-all/{jobId:guid}", GetAllEmployeeeSkillByJobAsync);
            // ------------------------------
            // Except soft delete endpoints
            // ------------------------------

            // GET all except deleted
            routeBuilder.MapGet("/except-deleted", GetAllExceptDeletedAsync);

            // GET by id except deleted
            routeBuilder.MapGet("/except-deleted/{id:guid}", GetByIdExceptDeletedAsync);

            // DELETE (soft delete) if not already deleted
            routeBuilder.MapDelete("/except-deleted/{id:guid}", DeleteExceptDeletedAsync);

            // Paging except deleted
            routeBuilder.MapGet("/paging/except-deleted", GetAllPagingExceptDeletedAsync);

            // GET all including deleted
            routeBuilder.MapGet("/including-deleted", GetAllIncludingDeletedAsync);


            // RESTORE deleted employee
            routeBuilder.MapPut("/restore/{id:guid}", RestoreAsync);
        }
        private static async Task<BaseResponse> GetSkillRequiredByJobAsync(
                           Guid jobId,
                           [FromServices] IEmployeeBusiness employeeBusiness,
                           bool notMatch = false)
        {
            if (notMatch == false)
            {
                return await employeeBusiness.GetUserMatchRequirementByJob(jobId);
            }
            else
            {
                return await employeeBusiness.GetUserMatchRequirementByJob(jobId, notMatch);
            }
        }
        //GetAllEmployeeeSkillByJobAsync
        private static async Task<BaseResponse> GetAllEmployeeeSkillByJobAsync(
                          Guid jobId,
                          [FromServices] IEmployeeBusiness employeeBusiness)
        {
           
            return await employeeBusiness.GetAllUsersByJobAsync(jobId);
            
        }
        // ===== SOFT DELETE HANDLERS =====
        private static async Task<BaseResponse> GetAllIncludingDeletedAsync(
            [FromServices] IEmployeeBusiness employeeBusiness)
        {
            return await employeeBusiness.GetAllIncludingDeletedAsync();
        }

        private static async Task<BaseResponse> RestoreAsync(
            Guid id,
            [FromServices] IEmployeeBusiness employeeBusiness)
        {
            return await employeeBusiness.RestoreAsync(id);
        }

        // ===== EXCEPT DELETED HANDLERS =====
        private static async Task<BaseResponse> GetAllExceptDeletedAsync(
            [FromServices] IEmployeeBusiness employeeBusiness)
        {
            return await employeeBusiness.GetAllExceptDeletedAsync();
        }

        private static async Task<BaseResponse> GetByIdExceptDeletedAsync(
            Guid id,
            [FromServices] IEmployeeBusiness employeeBusiness)
        {
            return await employeeBusiness.GetByIdExceptDeletedAsync(id);
        }

        private static async Task<BaseResponse> DeleteExceptDeletedAsync(
            Guid id,
            [FromServices] IEmployeeBusiness employeeBusiness)
        {
            return await employeeBusiness.DeleteExceptDeletedAsync(id);
        }

        private static async Task<BaseResponse> GetAllPagingExceptDeletedAsync(
            [FromQuery] int pageNumber,
            [FromQuery] int pageSize,
            [FromServices] IEmployeeBusiness employeeBusiness)
        {
            var pageParameters = new PageParameters { PageNumber = pageNumber, PageSize = pageSize };
            return await employeeBusiness.GetAllPagingExceptDeletedAsync(pageParameters);
        }

        // ===== BASIC CRUD HANDLERS =====
        private static async Task<BaseResponse> GetAllAsync([FromServices] IEmployeeBusiness employeeBusiness)
        {
            return await employeeBusiness.GetAllAsync();
        }

        private static async Task<BaseResponse> GetByIdAsync(Guid id, [FromServices] IEmployeeBusiness employeeBusiness)
        {
            return await employeeBusiness.GetByIdAsync(id);
        }

        private static async Task<BaseResponse> CreateAsync([FromBody] EmployeeDTO employeeDto, [FromServices] IEmployeeBusiness employeeBusiness)
        {
            return await employeeBusiness.CreateAsync(employeeDto);
        }

        private static async Task<BaseResponse> UpdateAsync(Guid id, [FromBody] EmployeeDTO employeeDto, [FromServices] IEmployeeBusiness employeeBusiness)
        {
            employeeDto.Id = id;
            return await employeeBusiness.UpdateAsync(employeeDto);
        }

        private static async Task<BaseResponse> DeleteAsync(Guid id, [FromServices] IEmployeeBusiness employeeBusiness)
        {
            return await employeeBusiness.DeleteAsync(id);
        }

        // ===== SEARCH HANDLERS =====
        private static async Task<BaseResponse> SearchEmployeesAsync(
            [FromServices] IEmployeeBusiness employeeBusiness,
            [FromQuery] string? search = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] int pageNumber = 1)
        {
            var pageParameters = new PageParameters
            {
                PageNumber = pageNumber > 0 ? pageNumber : page,
                PageSize = pageSize,
                Search = string.IsNullOrWhiteSpace(search) ? null : search
            };

            return await employeeBusiness.GetAllPagingWithProfilesAsync(pageParameters);
        }

        private static async Task<BaseResponse> GetAllPagingAsync(
            [FromQuery] int pageNumber,
            [FromQuery] int pageSize,
            [FromServices] IEmployeeBusiness employeeBusiness)
        {
            var pageParameters = new PageParameters { PageNumber = pageNumber, PageSize = pageSize };
            return await employeeBusiness.GetAllPagingAsync(pageParameters);
        }

        // ===== PROFILE RELATED HANDLERS =====
        private static async Task<BaseResponse> GetAllWithProfilesAsync([FromServices] IEmployeeBusiness employeeBusiness)
        {
            return await employeeBusiness.GetAllWithProfilesAsync();
        }

        private static async Task<BaseResponse> GetWithProfileByIdAsync(Guid id, [FromServices] IEmployeeBusiness employeeBusiness)
        {
            return await employeeBusiness.GetWithProfileByIdAsync(id);
        }

        private static async Task<BaseResponse> GetAllPagingWithProfilesAsync(
            [FromQuery] int pageNumber,
            [FromQuery] int pageSize,
            [FromServices] IEmployeeBusiness employeeBusiness,
            [FromQuery] string? search = null,
            [FromQuery] bool? isDeleted = null)
        {
            var pageParameters = new PageParameters 
            { 
                PageNumber = pageNumber, 
                PageSize = pageSize,
                Search = string.IsNullOrWhiteSpace(search) ? null : search
            };
            return await employeeBusiness.GetAllPagingWithProfilesAsync(pageParameters, isDeleted);
        }

        // ===== SEARCH AND FILTER HANDLERS =====

        private static async Task<BaseResponse> FilterEmployeesAsync(
            [FromBody] EmployeeFilterDTO filter,
            [FromServices] IEmployeeBusiness employeeBusiness)
        {
            return await employeeBusiness.FilterEmployeesAsync(filter);
        }


    }
}
