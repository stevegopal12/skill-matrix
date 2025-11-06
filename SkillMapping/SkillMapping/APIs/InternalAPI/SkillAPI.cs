using SkillMapping.Configuration;
using SkillMapping.Services.MasterData;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.MasterData;
using SkillMapping.Shared.DTOs.Paging;
using SkillMapping.Shared.Utilities;
using Microsoft.AspNetCore.Mvc;

namespace SkillMapping.APIs.InternalAPI
{
    public class SkillAPI
    {
        public SkillAPI(WebApplication app)
        {
            var routeBuilder = app.MapGroup($"{Constants.INTERNAL_API}/skills").WithMetadata(new ApiAuthorizeAttribute());

            // ===== BASIC CRUD =====
            routeBuilder.MapGet("/", GetAllAsync).WithMetadata(new ApiAuthorizeAttribute("SuperAdmin"));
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
            routeBuilder.MapGet("/by-category/{categoryId:guid}", GetListSkillByCategoriesAsync);
        }

        // ===== HANDLERS =====

        private static async Task<BaseResponse> GetAllAsync([FromServices] ISkillBusiness skillBusiness)
        {
            return await skillBusiness.GetAllAsync();
        }

        private static async Task<BaseResponse> GetByIdAsync(Guid id, [FromServices] ISkillBusiness skillBusiness)
        {
            return await skillBusiness.GetByIdAsync(id);
        }

        private static async Task<BaseResponse> CreateAsync([FromBody] SkillDTO skillDto, [FromServices] ISkillBusiness skillBusiness)
        {
            return await skillBusiness.CreateAsync(skillDto);
        }

        private static async Task<BaseResponse> UpdateAsync(Guid id, [FromBody] SkillDTO skillDto, [FromServices] ISkillBusiness skillBusiness)
        {
            skillDto.SkillId = id;
            return await skillBusiness.UpdateAsync(skillDto);
        }

        private static async Task<BaseResponse> DeleteAsync(Guid id, [FromServices] ISkillBusiness skillBusiness)
        {
            return await skillBusiness.DeleteAsync(id);
        }

        private static async Task<BaseResponse> GetAllPagingAsync(
            [FromQuery] int pageNumber,
            [FromQuery] int pageSize,
            [FromServices] ISkillBusiness skillBusiness,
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
            return await skillBusiness.GetAllPagingAsync(pageParameters);
        }

        // ===== EXCEPT DELETED =====
        private static async Task<BaseResponse> GetAllExceptDeletedAsync([FromServices] ISkillBusiness skillBusiness)
        {
            return await skillBusiness.GetAllExceptIsDeletedAsync();
        }

        private static async Task<BaseResponse> GetByIdExceptDeletedAsync(Guid id, [FromServices] ISkillBusiness skillBusiness)
        {
            return await skillBusiness.GetByIdExceptIsDeletedAsync(id);
        }

        private static async Task<BaseResponse> DeleteExceptDeletedAsync(Guid id, [FromServices] ISkillBusiness skillBusiness)
        {
            return await skillBusiness.DeleteExceptIsDeletedAsync(id);
        }

        private static async Task<BaseResponse> GetAllPagingExceptDeletedAsync(
            [FromQuery] int pageNumber,
            [FromQuery] int pageSize,
            [FromServices] ISkillBusiness skillBusiness,
            [FromQuery] string? search = null)
        {
            var pageParameters = new PageParameters { 
                PageNumber = pageNumber,
                PageSize = pageSize,
                Search = string.IsNullOrWhiteSpace(search) ? null : search
            };
            return await skillBusiness.GetAllPagingExceptIsDeletedAsync(pageParameters);
        }
        // ===== RESTORE =====
        private static async Task<BaseResponse> RestoreAsync(Guid id, [FromServices] ISkillBusiness skillBusiness)
        {
            return await skillBusiness.RestoreAsync(id);
        }
        // ===== CUSTOM HANDLER =====
        private static async Task<BaseResponse> GetListSkillByCategoriesAsync(
            Guid categoryId,
            [FromServices] ISkillBusiness skillBusiness)
        {
            return await skillBusiness.GetListSkillByCategoriesAsync(categoryId);
        }
    }
}
