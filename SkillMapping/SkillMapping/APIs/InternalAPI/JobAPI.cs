using SkillMapping.Client.Services.MasterData;
using SkillMapping.Configuration;
using SkillMapping.Services.MasterData;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.MasterData;
using SkillMapping.Shared.DTOs.Paging;
using SkillMapping.Shared.Utilities;
using Microsoft.AspNetCore.Mvc;

namespace SkillMapping.APIs.InternalAPI
{
    public class JobAPI
    {
        public JobAPI(WebApplication app)
        {
            var routeBuilder = app.MapGroup($"{Constants.INTERNAL_API}/job");
            //.WithMetadata(new ApiAuthorizeAttribute());

            // ===== BASIC CRUD =====
            routeBuilder.MapGet("/", GetAllAsync);
            routeBuilder.MapGet("/{id:guid}", GetByIdAsync);
            routeBuilder.MapPost("/", CreateAsync);
            routeBuilder.MapPut("/{id:guid}", UpdateAsync);
            routeBuilder.MapDelete("/{id:guid}", DeleteAsync);

            // ===== PAGING =====
            routeBuilder.MapGet("/paging", GetAllPagingAsync);

            // ===== EXCEPT SOFT DELETED =====
            routeBuilder.MapGet("/except-deleted", GetAllExceptDeletedAsync);
            routeBuilder.MapGet("/except-deleted/{id:guid}", GetByIdExceptDeletedAsync);
            routeBuilder.MapDelete("/except-deleted/{id:guid}", DeleteExceptDeletedAsync);
            routeBuilder.MapGet("/paging/except-deleted", GetAllPagingExceptDeletedAsync);
            // ===== RESTORE =====
            routeBuilder.MapPut("/restore/{id:guid}", RestoreAsync);
        }

        // ===== HANDLERS =====

        private static async Task<BaseResponse> GetAllAsync([FromServices] IJobBusiness jobBusiness)
        {
            return await jobBusiness.GetAllAsync();
        }

        private static async Task<BaseResponse> GetByIdAsync(Guid id, [FromServices] IJobBusiness jobBusiness)
        {
            return await jobBusiness.GetByIdAsync(id);
        }

        private static async Task<BaseResponse> CreateAsync([FromBody] JobDTO jobDto, [FromServices] IJobBusiness jobBusiness)
        {
            return await jobBusiness.CreateAsync(jobDto);
        }

        private static async Task<BaseResponse> UpdateAsync(Guid id, [FromBody] JobDTO jobDto, [FromServices] IJobBusiness jobBusiness)
        {
            jobDto.Id = id;
            return await jobBusiness.UpdateAsync(jobDto);
        }

        private static async Task<BaseResponse> DeleteAsync(Guid id, [FromServices] IJobBusiness jobBusiness)
        {
            // Hard delete 
            return await jobBusiness.DeleteAsync(id);
        }

        // ===== PAGING =====
        private static async Task<BaseResponse> GetAllPagingAsync(
            [FromQuery] int pageNumber,
            [FromQuery] int pageSize,
            [FromServices] IJobBusiness jobBusiness,
            [FromQuery] string? search = null,
            [FromQuery] bool? isDeleted = null)
        {
            var pageParameters = new PageParameters
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                Search = string.IsNullOrWhiteSpace(search) ? null : search,
                IsDeleted = isDeleted
            };
            return await jobBusiness.GetAllPagingAsync(pageParameters);
        }

        // ===== EXCEPT DELETED =====
        private static async Task<BaseResponse> GetAllExceptDeletedAsync([FromServices] IJobBusiness jobBusiness)
        {
            return await jobBusiness.GetAllExceptIsDeletedAsync();
        }

        private static async Task<BaseResponse> GetByIdExceptDeletedAsync(Guid id, [FromServices] IJobBusiness jobBusiness)
        {
            return await jobBusiness.GetByIdExceptIsDeletedAsync(id);
        }

        private static async Task<BaseResponse> DeleteExceptDeletedAsync(Guid id, [FromServices] IJobBusiness jobBusiness)
        {
            // Soft delete (set IsDeleted = true)
            return await jobBusiness.DeleteExceptIsDeletedAsync(id);
        }

        private static async Task<BaseResponse> GetAllPagingExceptDeletedAsync(
            [FromQuery] int pageNumber,
            [FromQuery] int pageSize,
            [FromServices] IJobBusiness jobBusiness,
            [FromQuery] string? search = null)
        {
            var pageParameters = new PageParameters
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                Search = string.IsNullOrWhiteSpace(search) ? null : search
            };
            return await jobBusiness.GetAllPagingExceptIsDeletedAsync(pageParameters);
        }
        // ===== RESTORE =====
        private static async Task<BaseResponse> RestoreAsync(Guid id, [FromServices] IJobBusiness jobBusiness)
        {
            return await jobBusiness.RestoreAsync(id);
        }
    }
}
