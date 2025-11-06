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
    public class MasterDataAPI
    {
        public MasterDataAPI(WebApplication app)
        {
            var routeBuilder = app.MapGroup($"{Constants.INTERNAL_API}/master-data");
            //.WithMetadata(new ApiAuthorizeAttribute());

            // GET all aGMasterDatas
            routeBuilder.MapGet("/", GetAllAsync);

            // GET aGMasterData by id
            routeBuilder.MapGet("/{id:guid}", GetByIdAsync);

            // CREATE new aGMasterData
            routeBuilder.MapPost("/", CreateAsync);

            // UPDATE existing aGMasterData
            routeBuilder.MapPut("/{id:guid}", UpdateAsync);

            // DELETE aGMasterData by id
            routeBuilder.MapDelete("/{id:guid}", DeleteAsync);

            // Paging aGMasterData by id
            routeBuilder.MapGet("/paging", GetAllPagingCategories);

            // GET aGMasterData by type
            routeBuilder.MapGet("/type/{type:int}", GetByTypeAsync);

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


        }
        // ===== EXCEPT DELETED HANDLERS =====
        private static async Task<BaseResponse> GetAllExceptDeletedAsync(
            [FromServices] IMasterDataBusiness aGMasterDataBusiness)
        {
            return await aGMasterDataBusiness.GetAllExceptIsDeletedAsync();
        }

        private static async Task<BaseResponse> GetByIdExceptDeletedAsync(
            Guid id,
            [FromServices] IMasterDataBusiness aGMasterDataBusiness)
        {
            return await aGMasterDataBusiness.GetByIdExceptIsDeletedAsync(id);
        }

        private static async Task<BaseResponse> DeleteExceptDeletedAsync(
            Guid id,
            [FromServices] IMasterDataBusiness aGMasterDataBusiness)
        {
            return await aGMasterDataBusiness.DeleteExceptIsDeletedAsync(id);
        }

        private static async Task<BaseResponse> GetAllPagingExceptDeletedAsync(
            [FromQuery] int pageNumber,
            [FromQuery] int pageSize,
            [FromServices] IMasterDataBusiness aGMasterDataBusiness)
        {
            var pageParameters = new PageParameters { PageNumber = pageNumber, PageSize = pageSize };
            return await aGMasterDataBusiness.GetAllPagingExceptIsDeletedAsync(pageParameters);
        }

        private static async Task<BaseResponse> GetAllPagingCategories(
                                            [FromQuery] int pageNumber,
                                            [FromQuery] int pageSize,
                                            [FromServices] IMasterDataBusiness aGMasterDataBusiness,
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
            var response = await aGMasterDataBusiness.GetAllPagingAsync(pageParameters);
            return response;
        }

        private static async Task<BaseResponse> GetAllAsync([FromServices] IMasterDataBusiness aGMasterDataBusiness)
        {
            return await aGMasterDataBusiness.GetAllAsync();
        }

        private static async Task<BaseResponse> GetByIdAsync(Guid id, [FromServices] IMasterDataBusiness aGMasterDataBusiness)
        {
            return await aGMasterDataBusiness.GetByIdAsync(id);
        }

        private static async Task<BaseResponse> CreateAsync([FromBody] MasterDataDTO aGMasterDataDto, [FromServices] IMasterDataBusiness aGMasterDataBusiness)
        {
            return await aGMasterDataBusiness.CreateAsync(aGMasterDataDto);
        }

        private static async Task<BaseResponse> UpdateAsync(Guid id, [FromBody] MasterDataDTO aGMasterDataDto, [FromServices] IMasterDataBusiness aGMasterDataBusiness)
        {
            aGMasterDataDto.Id = id;
            return await aGMasterDataBusiness.UpdateAsync(aGMasterDataDto);
        }

        private static async Task<BaseResponse> DeleteAsync(Guid id, [FromServices] IMasterDataBusiness aGMasterDataBusiness)
        {
            return await aGMasterDataBusiness.DeleteAsync(id);
        }

        private static async Task<BaseResponse> GetByTypeAsync(int type, [FromServices] IMasterDataBusiness aGMasterDataBusiness)
        {
            return await aGMasterDataBusiness.GetByTypeAsync(type);
        }
    }
}
