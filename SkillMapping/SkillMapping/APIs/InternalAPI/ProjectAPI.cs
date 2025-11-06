using SkillMapping.Services.MasterData;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.MasterData;
using SkillMapping.Shared.DTOs.Paging;
using SkillMapping.Shared.Utilities;
using Microsoft.AspNetCore.Mvc;

namespace SkillMapping.APIs.InternalAPI
{
    public class ProjectAPI
    {
        public ProjectAPI(WebApplication app)
        {
            var routeBuilder = app.MapGroup($"{Constants.INTERNAL_API}/project");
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

        private static async Task<BaseResponse> GetAllAsync([FromServices] IProjectBusiness projectBusiness)
        {
            return await projectBusiness.GetAllAsync();
        }

        private static async Task<BaseResponse> GetByIdAsync(Guid id, [FromServices] IProjectBusiness projectBusiness)
        {
            return await projectBusiness.GetByIdAsync(id);
        }

        private static async Task<BaseResponse> CreateAsync([FromBody] JobDTO projectDto, [FromServices] IProjectBusiness projectBusiness)
        {
            return await projectBusiness.CreateAsync(projectDto);
        }

        private static async Task<BaseResponse> UpdateAsync(Guid id, [FromBody] JobDTO projectDto, [FromServices] IProjectBusiness projectBusiness)
        {
            projectDto.Id = id;
            return await projectBusiness.UpdateAsync(projectDto);
        }

        private static async Task<BaseResponse> DeleteAsync(Guid id, [FromServices] IProjectBusiness projectBusiness)
        {
            // Hard delete
            return await projectBusiness.DeleteAsync(id);
        }

        // ===== PAGING =====
        private static async Task<BaseResponse> GetAllPagingAsync(
            [FromQuery] int pageNumber,
            [FromQuery] int pageSize,
            [FromServices] IProjectBusiness projectBusiness,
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
            return await projectBusiness.GetAllPagingAsync(pageParameters);
        }

        // ===== EXCEPT DELETED =====
        private static async Task<BaseResponse> GetAllExceptDeletedAsync([FromServices] IProjectBusiness projectBusiness)
        {
            return await projectBusiness.GetAllExceptIsDeletedAsync();
        }

        private static async Task<BaseResponse> GetByIdExceptDeletedAsync(Guid id, [FromServices] IProjectBusiness projectBusiness)
        {
            return await projectBusiness.GetByIdExceptIsDeletedAsync(id);
        }

        private static async Task<BaseResponse> DeleteExceptDeletedAsync(Guid id, [FromServices] IProjectBusiness projectBusiness)
        {
            // Soft delete (set IsDeleted = true)
            return await projectBusiness.DeleteExceptIsDeletedAsync(id);
        }

        private static async Task<BaseResponse> GetAllPagingExceptDeletedAsync(
            [FromQuery] int pageNumber,
            [FromQuery] int pageSize,
            [FromServices] IProjectBusiness projectBusiness,
            [FromQuery] string? search = null)
        {
            var pageParameters = new PageParameters
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                Search = string.IsNullOrWhiteSpace(search) ? null : search
            };
            return await projectBusiness.GetAllPagingExceptIsDeletedAsync(pageParameters);
        }

        // ===== RESTORE =====
        private static async Task<BaseResponse> RestoreAsync(Guid id, [FromServices] IProjectBusiness projectBusiness)
        {
            return await projectBusiness.RestoreAsync(id);
        }
    }
}
