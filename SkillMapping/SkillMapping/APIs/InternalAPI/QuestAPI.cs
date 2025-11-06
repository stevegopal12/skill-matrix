using SkillMapping.Services.MasterData;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.MasterData;
using SkillMapping.Shared.DTOs.Paging;
using SkillMapping.Shared.Utilities;
using Microsoft.AspNetCore.Mvc;

namespace SkillMapping.APIs.InternalAPI
{
    public class QuestAPI
    {
        public QuestAPI(WebApplication app)
        {
            var routeBuilder = app.MapGroup($"{Constants.INTERNAL_API}/quests");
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
            routeBuilder.MapGet("/by-badge/{badgeId:guid}", GetQuestByBadgeIdAsync);
        }

        // ===== HANDLERS =====

        private static async Task<BaseResponse> GetAllAsync([FromServices] IQuestBusiness questBusiness)
        {
            return await questBusiness.GetAllAsync();
        }

        private static async Task<BaseResponse> GetByIdAsync(Guid id, [FromServices] IQuestBusiness questBusiness)
        {
            return await questBusiness.GetByIdAsync(id);
        }

        private static async Task<BaseResponse> CreateAsync([FromBody] QuestDTO questDto, [FromServices] IQuestBusiness questBusiness)
        {
            return await questBusiness.CreateAsync(questDto);
        }

        private static async Task<BaseResponse> UpdateAsync(Guid id, [FromBody] QuestDTO questDto, [FromServices] IQuestBusiness questBusiness)
        {
            questDto.Id = id;
            return await questBusiness.UpdateAsync(questDto);
        }

        private static async Task<BaseResponse> DeleteAsync(Guid id, [FromServices] IQuestBusiness questBusiness)
        {
            return await questBusiness.DeleteAsync(id);
        }

        private static async Task<BaseResponse> GetAllPagingAsync(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null,
            [FromQuery] bool? isDeleted = null,
            [FromServices] IQuestBusiness questBusiness = null)
        {
            var pageParameters = new PageParameters
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                Search = search,
                IsDeleted = isDeleted
            };
            return await questBusiness.GetAllPagingAsync(pageParameters);
        }

        private static async Task<BaseResponse> GetAllExceptDeletedAsync([FromServices] IQuestBusiness questBusiness)
        {
            return await questBusiness.GetAllExceptIsDeletedAsync();
        }

        private static async Task<BaseResponse> GetByIdExceptDeletedAsync(Guid id, [FromServices] IQuestBusiness questBusiness)
        {
            return await questBusiness.GetByIdExceptIsDeletedAsync(id);
        }

        private static async Task<BaseResponse> DeleteExceptDeletedAsync(Guid id, [FromServices] IQuestBusiness questBusiness)
        {
            return await questBusiness.DeleteExceptIsDeletedAsync(id);
        }

        private static async Task<BaseResponse> RestoreAsync(Guid id, [FromServices] IQuestBusiness questBusiness)
        {
            return await questBusiness.RestoreAsync(id);
        }
        private static async Task<BaseResponse?> GetQuestByBadgeIdAsync(
            Guid badgeId,
            [FromServices] IQuestBusiness questBusiness)
        {
            return await questBusiness.GetQuestByBadgeId(badgeId);
        }
    }
}
