using SkillMapping.Services.MasterData;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.MasterData;
using SkillMapping.Shared.DTOs.Paging;
using SkillMapping.Shared.Utilities;
using Microsoft.AspNetCore.Mvc;

namespace SkillMapping.APIs.InternalAPI
{
    
        public class BadgeAPI
        {
            public BadgeAPI(WebApplication app)
            {
                var routeBuilder = app.MapGroup($"{Constants.INTERNAL_API}/badges");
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
             
            }

            // ===== HANDLERS =====
            private static async Task<BaseResponse> GetAllAsync([FromServices] IBadgeBusiness badgeBusiness)
            {
                return await badgeBusiness.GetAllAsync();
            }

            private static async Task<BaseResponse> GetByIdAsync(Guid id, [FromServices] IBadgeBusiness badgeBusiness)
            {
                return await badgeBusiness.GetByIdAsync(id);
            }

            private static async Task<BaseResponse> CreateAsync([FromBody] BadgeDTO badgeDto, [FromServices] IBadgeBusiness badgeBusiness)
            {
                return await badgeBusiness.CreateAsync(badgeDto);
            }

            private static async Task<BaseResponse> UpdateAsync(Guid id, [FromBody] BadgeDTO badgeDto, [FromServices] IBadgeBusiness badgeBusiness)
            {
                badgeDto.Id = id;
                return await badgeBusiness.UpdateAsync(badgeDto);
            }

            private static async Task<BaseResponse> DeleteAsync(Guid id, [FromServices] IBadgeBusiness badgeBusiness)
            {
                return await badgeBusiness.DeleteAsync(id);
            }

            private static async Task<BaseResponse> GetAllPagingAsync(
                [FromQuery] int pageNumber,
                [FromQuery] int pageSize,
                [FromServices] IBadgeBusiness badgeBusiness,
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
                return await badgeBusiness.GetAllPagingAsync(pageParameters);
            }

            // ===== EXCEPT DELETED =====
            private static async Task<BaseResponse> GetAllExceptDeletedAsync([FromServices] IBadgeBusiness badgeBusiness)
            {
                return await badgeBusiness.GetAllExceptIsDeletedAsync();
            }

            private static async Task<BaseResponse> GetByIdExceptDeletedAsync(Guid id, [FromServices] IBadgeBusiness badgeBusiness)
            {
                return await badgeBusiness.GetByIdExceptIsDeletedAsync(id);
            }

            private static async Task<BaseResponse> DeleteExceptDeletedAsync(Guid id, [FromServices] IBadgeBusiness badgeBusiness)
            {
                return await badgeBusiness.DeleteExceptIsDeletedAsync(id);
            }

            private static async Task<BaseResponse> GetAllPagingExceptDeletedAsync(
                [FromQuery] int pageNumber,
                [FromQuery] int pageSize,
                [FromServices] IBadgeBusiness badgeBusiness,
                [FromQuery] string? search = null)
            {
                var pageParameters = new PageParameters
                {
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    Search = string.IsNullOrWhiteSpace(search) ? null : search
                };
                return await badgeBusiness.GetAllPagingExceptIsDeletedAsync(pageParameters);
            }

            // ===== RESTORE =====
            private static async Task<BaseResponse> RestoreAsync(Guid id, [FromServices] IBadgeBusiness badgeBusiness)
            {
                return await badgeBusiness.RestoreAsync(id);
            }

          
        }
 
}
