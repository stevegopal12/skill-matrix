using SkillMapping.Configuration;
using SkillMapping.Services.MasterData;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.MasterData;
using SkillMapping.Shared.DTOs.Paging;
using SkillMapping.Shared.Utilities;
using Microsoft.AspNetCore.Mvc;

namespace SkillMapping.APIs.InternalAPI
{
    public class BadgeQuestAPI
    {
        public BadgeQuestAPI(WebApplication app)
        {
            var routeBuilder = app.MapGroup($"{Constants.INTERNAL_API}/badge-quests");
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

            // ===== RESTORE =====
            routeBuilder.MapPut("/restore/{id:guid}", RestoreAsync);

            // ===== CUSTOM =====
            routeBuilder.MapPost("/enroll/{badgeId:guid}", EnrollBadgeRequestAsync);
            routeBuilder.MapGet("/user-badges/{userProfileId:guid}", GetUserBadgesWithCompletionAsync);
        }

        // ===== HANDLERS =====

        private static async Task<BaseResponse> GetAllAsync([FromServices] IBadgeQuestBusiness badgeQuestBusiness)
        {
            return await badgeQuestBusiness.GetAllAsync();
        }

        private static async Task<BaseResponse> GetByIdAsync(Guid id, [FromServices] IBadgeQuestBusiness badgeQuestBusiness)
        {
            return await badgeQuestBusiness.GetByIdAsync(id);
        }

        private static async Task<BaseResponse> CreateAsync([FromBody] BadgeQuestDTO dto, [FromServices] IBadgeQuestBusiness badgeQuestBusiness)
        {
            return await badgeQuestBusiness.CreateAsync(dto);
        }

        private static async Task<BaseResponse> UpdateAsync(Guid id, [FromBody] BadgeQuestDTO dto, [FromServices] IBadgeQuestBusiness badgeQuestBusiness)
        {
            dto.Id = id;
            return await badgeQuestBusiness.UpdateAsync(dto);
        }

        private static async Task<BaseResponse> DeleteAsync(Guid id, [FromServices] IBadgeQuestBusiness badgeQuestBusiness)
        {
            return await badgeQuestBusiness.DeleteAsync(id);
        }

        private static async Task<BaseResponse> GetAllPagingAsync(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null,
            [FromQuery] bool? isDeleted = null,
            [FromServices] IBadgeQuestBusiness badgeQuestBusiness = null)
        {
            var pageParameters = new PageParameters
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                Search = search,
                IsDeleted = isDeleted
            };
            return await badgeQuestBusiness.GetAllPagingAsync(pageParameters);
        }

        private static async Task<BaseResponse> GetAllExceptDeletedAsync([FromServices] IBadgeQuestBusiness badgeQuestBusiness)
        {
            return await badgeQuestBusiness.GetAllExceptIsDeletedAsync();
        }

        private static async Task<BaseResponse> GetByIdExceptDeletedAsync(Guid id, [FromServices] IBadgeQuestBusiness badgeQuestBusiness)
        {
            return await badgeQuestBusiness.GetByIdExceptIsDeletedAsync(id);
        }

        private static async Task<BaseResponse> DeleteExceptDeletedAsync(Guid id, [FromServices] IBadgeQuestBusiness badgeQuestBusiness)
        {
            return await badgeQuestBusiness.DeleteExceptIsDeletedAsync(id);
        }

        private static async Task<BaseResponse> RestoreAsync(Guid id, [FromServices] IBadgeQuestBusiness badgeQuestBusiness)
        {
            return await badgeQuestBusiness.RestoreAsync(id);
        }

        private static async Task<BaseResponse> EnrollBadgeRequestAsync(Guid badgeId, [FromServices] IBadgeQuestBusiness badgeQuestBusiness)
        {
            return await badgeQuestBusiness.EncrollBadgeRequest(badgeId);
        }

        private static async Task<BaseResponse> GetUserBadgesWithCompletionAsync(Guid userProfileId, [FromServices] IBadgeQuestBusiness badgeQuestBusiness)
        {
            return await badgeQuestBusiness.GetUserBadgesWithCompletionAsync(userProfileId);
        }
    }

}
