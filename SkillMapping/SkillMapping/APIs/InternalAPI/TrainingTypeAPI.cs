using SkillMapping.Services.MasterData;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.MasterData;
using SkillMapping.Shared.DTOs.Paging;
using SkillMapping.Shared.Utilities;
using Microsoft.AspNetCore.Mvc;

namespace SkillMapping.APIs.InternalAPI
{
    public class TrainingTypeAPI
    {
        public TrainingTypeAPI(WebApplication app)
        {
            var routeBuilder = app.MapGroup($"{Constants.INTERNAL_API}/training-types");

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

        private static async Task<BaseResponse> GetAllAsync([FromServices] ITrainingTypeBusiness business)
            => await business.GetAllAsync();

        private static async Task<BaseResponse> GetByIdAsync(Guid id, [FromServices] ITrainingTypeBusiness business)
            => await business.GetByIdAsync(id);

        private static async Task<BaseResponse> CreateAsync([FromBody] TrainingTypeDTO dto, [FromServices] ITrainingTypeBusiness business)
            => await business.CreateAsync(dto);

        private static async Task<BaseResponse> UpdateAsync(Guid id, [FromBody] TrainingTypeDTO dto, [FromServices] ITrainingTypeBusiness business)
        {
            dto.Id = id;
            return await business.UpdateAsync(dto);
        }

        private static async Task<BaseResponse> DeleteAsync(Guid id, [FromServices] ITrainingTypeBusiness business)
            => await business.DeleteAsync(id);

        private static async Task<BaseResponse> GetAllPagingAsync(
            [FromQuery] int pageNumber,
            [FromQuery] int pageSize,
            [FromServices] ITrainingTypeBusiness business,
            [FromQuery] string? search = null)
        {
            var pageParameters = new PageParameters
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                Search = string.IsNullOrWhiteSpace(search) ? null : search
            };
            return await business.GetAllPagingAsync(pageParameters);
        }
        // ===== EXCEPT SOFT DELETED =====
        private static async Task<BaseResponse> GetAllExceptDeletedAsync([FromServices] ITrainingTypeBusiness business)
            => await business.GetAllExceptIsDeletedAsync();

        private static async Task<BaseResponse> GetByIdExceptDeletedAsync(Guid id, [FromServices] ITrainingTypeBusiness business)
            => await business.GetByIdExceptIsDeletedAsync(id);

        private static async Task<BaseResponse> DeleteExceptDeletedAsync(Guid id, [FromServices] ITrainingTypeBusiness business)
            => await business.DeleteExceptIsDeletedAsync(id);

        private static async Task<BaseResponse> GetAllPagingExceptDeletedAsync(
            [FromQuery] int pageNumber,
            [FromQuery] int pageSize,
            [FromServices] ITrainingTypeBusiness business,
            [FromQuery] string? search = null)
        {
            var pageParameters = new PageParameters
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                Search = string.IsNullOrWhiteSpace(search) ? null : search
            };
            return await business.GetAllPagingExceptIsDeletedAsync(pageParameters);
        }
        // ===== RESTORE =====
        private static async Task<BaseResponse> RestoreAsync(Guid id, [FromServices] ITrainingTypeBusiness business)
        {
            return await business.RestoreAsync(id);
        }
    }
}
