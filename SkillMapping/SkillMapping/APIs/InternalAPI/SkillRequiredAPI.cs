using SkillMapping.Services.MasterData;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.MasterData;
using SkillMapping.Shared.DTOs.Paging;
using SkillMapping.Shared.Utilities;
using Microsoft.AspNetCore.Mvc;

namespace SkillMapping.APIs.InternalAPI
{

    public class SkillRequiredAPI
    {
        public SkillRequiredAPI(WebApplication app)
        {
            var routeBuilder = app.MapGroup($"{Constants.INTERNAL_API}/skill-requireds");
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

            // ===== CUSTOM =====
            routeBuilder.MapGet("/by-job/{jobId:guid}", GetSkillRequiredByJobAsync);
            routeBuilder.MapGet("/by-job/passed-percent/{jobId:guid}", GetPercentPassedByJobAsync);
        }

        // ===== HANDLERS =====

        private static async Task<BaseResponse> GetAllAsync([FromServices] ISkillRequiredBusiness skillRequiredBusiness)
        {
            return await skillRequiredBusiness.GetAllAsync();
        }

        private static async Task<BaseResponse> GetByIdAsync(Guid id, [FromServices] ISkillRequiredBusiness skillRequiredBusiness)
        {
            return await skillRequiredBusiness.GetByIdAsync(id);
        }

        private static async Task<BaseResponse> CreateAsync([FromBody] SkillRequiredDTO dto, [FromServices] ISkillRequiredBusiness skillRequiredBusiness)
        {
            return await skillRequiredBusiness.CreateAsync(dto);
        }

        private static async Task<BaseResponse> UpdateAsync(Guid id, [FromBody] SkillRequiredDTO dto, [FromServices] ISkillRequiredBusiness skillRequiredBusiness)
        {
            dto.Id = id;
            return await skillRequiredBusiness.UpdateAsync(dto);
        }

        private static async Task<BaseResponse> DeleteAsync(Guid id, [FromServices] ISkillRequiredBusiness skillRequiredBusiness)
        {
            return await skillRequiredBusiness.DeleteAsync(id);
        }

        private static async Task<BaseResponse> GetAllPagingAsync(
            [FromQuery] int pageNumber,
            [FromQuery] int pageSize,
            [FromServices] ISkillRequiredBusiness skillRequiredBusiness,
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
            return await skillRequiredBusiness.GetAllPagingAsync(pageParameters);
        }

        // ===== EXCEPT DELETED =====
        private static async Task<BaseResponse> GetAllExceptDeletedAsync([FromServices] ISkillRequiredBusiness skillRequiredBusiness)
        {
            return await skillRequiredBusiness.GetAllExceptIsDeletedAsync();
        }

        private static async Task<BaseResponse> GetByIdExceptDeletedAsync(Guid id, [FromServices] ISkillRequiredBusiness skillRequiredBusiness)
        {
            return await skillRequiredBusiness.GetByIdExceptIsDeletedAsync(id);
        }

        private static async Task<BaseResponse> DeleteExceptDeletedAsync(Guid id, [FromServices] ISkillRequiredBusiness skillRequiredBusiness)
        {
            return await skillRequiredBusiness.DeleteExceptIsDeletedAsync(id);
        }

        private static async Task<BaseResponse> GetAllPagingExceptDeletedAsync(
            [FromQuery] int pageNumber,
            [FromQuery] int pageSize,
            [FromServices] ISkillRequiredBusiness skillRequiredBusiness,
            [FromQuery] string? search = null)
        {
            var pageParameters = new PageParameters
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                Search = string.IsNullOrWhiteSpace(search) ? null : search
            };
            return await skillRequiredBusiness.GetAllPagingExceptIsDeletedAsync(pageParameters);
        }
        // ===== RESTORE =====
        private static async Task<BaseResponse> RestoreAsync(Guid id, [FromServices] ISkillRequiredBusiness skillRequiredBusiness)
        {
            return await skillRequiredBusiness.RestoreAsync(id);
        }
        // ===== CUSTOM HANDLER =====
        private static async Task<BaseResponse> GetSkillRequiredByJobAsync(
            Guid jobId,
            [FromServices] ISkillRequiredBusiness skillRequiredBusiness)
        {
            return await skillRequiredBusiness.GetSkillRequiredByJobAsync(jobId);
        }
        private static async Task<BaseResponse> GetPercentPassedByJobAsync(
          Guid jobId,
          [FromServices] ISkillRequiredBusiness skillRequiredBusiness)
        {
            return await skillRequiredBusiness.GetPercentPassedByJobAsync(jobId);
        }
    }


}
