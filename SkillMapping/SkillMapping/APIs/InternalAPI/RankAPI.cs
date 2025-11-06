using SkillMapping.Services.MasterData;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.MasterData;
using SkillMapping.Shared.DTOs.Paging;
using SkillMapping.Shared.Utilities;
using Microsoft.AspNetCore.Mvc;

namespace SkillMapping.APIs.InternalAPI
{
    public class RankAPI
    {
        public RankAPI(WebApplication app)
        {
            var routeBuilder = app.MapGroup($"{Constants.INTERNAL_API}/ranks");
            //.WithMetadata(new ApiAuthorizeAttribute());

            // ===== BASIC CRUD =====
            routeBuilder.MapGet("/", GetAllAsync);
            routeBuilder.MapGet("/{id:guid}", GetByIdAsync);
            routeBuilder.MapPost("/", CreateAsync);
            routeBuilder.MapPut("/{id:guid}", UpdateAsync);
            routeBuilder.MapDelete("/{id:guid}", DeleteAsync);

            // ===== PAGING =====
            routeBuilder.MapGet("/paging", GetAllPagingAsync);
            routeBuilder.MapPost("/paging/filter", GetRanksWithFiltersAsync);

            // ===== EXCEPT SOFT DELETED =====
            routeBuilder.MapGet("/except-deleted", GetAllExceptDeletedAsync);
            routeBuilder.MapGet("/except-deleted/{id:guid}", GetByIdExceptDeletedAsync);
            routeBuilder.MapDelete("/except-deleted/{id:guid}", DeleteExceptDeletedAsync);
            routeBuilder.MapGet("/paging/except-deleted", GetAllPagingExceptDeletedAsync);

            // ===== RESTORE =====
            routeBuilder.MapPut("/restore/{id:guid}", RestoreAsync);
            // ===== CUSTOM =====
            routeBuilder.MapGet("/user/{profileId:guid}", GetUserRankAsync);
        }

        // ===== HANDLERS =====

        private static async Task<BaseResponse> GetAllAsync([FromServices] IRankBusiness rankBusiness)
        {
            return await rankBusiness.GetAllAsync();
        }

        private static async Task<BaseResponse> GetByIdAsync(Guid id, [FromServices] IRankBusiness rankBusiness)
        {
            return await rankBusiness.GetByIdAsync(id);
        }

        private static async Task<BaseResponse> CreateAsync([FromBody] RankDTO rankDto, [FromServices] IRankBusiness rankBusiness)
        {
            return await rankBusiness.CreateAsync(rankDto);
        }

        private static async Task<BaseResponse> UpdateAsync(Guid id, [FromBody] RankDTO rankDto, [FromServices] IRankBusiness rankBusiness)
        {
            rankDto.Id = id;
            return await rankBusiness.UpdateAsync(rankDto);
        }

        private static async Task<BaseResponse> DeleteAsync(Guid id, [FromServices] IRankBusiness rankBusiness)
        {
            return await rankBusiness.DeleteAsync(id);
        }

        private static async Task<BaseResponse> GetAllPagingAsync(
            [FromQuery] int pageNumber,
            [FromQuery] int pageSize,
            [FromServices] IRankBusiness rankBusiness,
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
            return await rankBusiness.GetAllUserRankPagingAsync(pageParameters);
        }

        private static async Task<BaseResponse> GetRanksWithFiltersAsync(
            [FromBody] RankPageParameters pageParameters,
            [FromServices] IRankBusiness rankBusiness)
        {
            return await rankBusiness.GetRanksWithFiltersAsync(pageParameters);
        }

        // ===== EXCEPT DELETED =====
        private static async Task<BaseResponse> GetAllExceptDeletedAsync([FromServices] IRankBusiness rankBusiness)
        {
            return await rankBusiness.GetAllExceptIsDeletedAsync();
        }

        private static async Task<BaseResponse> GetByIdExceptDeletedAsync(Guid id, [FromServices] IRankBusiness rankBusiness)
        {
            return await rankBusiness.GetByIdExceptIsDeletedAsync(id);
        }

        private static async Task<BaseResponse> DeleteExceptDeletedAsync(Guid id, [FromServices] IRankBusiness rankBusiness)
        {
            return await rankBusiness.DeleteExceptIsDeletedAsync(id);
        }

        private static async Task<BaseResponse> GetAllPagingExceptDeletedAsync(
            [FromQuery] int pageNumber,
            [FromQuery] int pageSize,
            [FromServices] IRankBusiness rankBusiness,
            [FromQuery] string? search = null)
        {
            var pageParameters = new PageParameters
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                Search = string.IsNullOrWhiteSpace(search) ? null : search
            };
            return await rankBusiness.GetAllPagingExceptIsDeletedAsync(pageParameters);
        }

        // ===== RESTORE =====
        private static async Task<BaseResponse> RestoreAsync(Guid id, [FromServices] IRankBusiness rankBusiness)
        {
            return await rankBusiness.RestoreAsync(id);
        }
        // ===== CUSTOM HANDLER =====
        private static async Task<BaseResponse> GetUserRankAsync(Guid profileId, [FromServices] IRankBusiness rankBusiness)
            => await rankBusiness.GetUserRankAsync(profileId);
    }
}
