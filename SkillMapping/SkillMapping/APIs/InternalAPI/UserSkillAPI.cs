using SkillMapping.Configuration;
using SkillMapping.Services.MasterData;
using SkillMapping.Services.UserSkillService;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.UserSkill;
using SkillMapping.Shared.Enums;
using SkillMapping.Shared.Utilities;
using Microsoft.AspNetCore.Mvc;

namespace SkillMapping.APIs.InternalAPI
{
    public class UserSkillAPI
    {
        public UserSkillAPI(WebApplication app)
        {
            var routeBuilder = app.MapGroup($"{Constants.INTERNAL_API}/user-skills");

            // ------------------------------
            // Custom endpoints for approval workflow
            // ------------------------------

            // CREATE new user skill request
            routeBuilder.MapPost("/create-request", CreateRequestAsync);

            // GET pending requests
            routeBuilder.MapGet("/pending", GetPendingRequestsAsync);

            // GET requests by status (optional parameter)
            routeBuilder.MapGet("/by-status", GetByStatusAsync);
            routeBuilder.MapGet("/by-status/{status}", GetByStatusAsync);

            // Paging endpoints
            routeBuilder.MapGet("/pending/paging", GetPendingRequestsPagedAsync);
            routeBuilder.MapGet("/by-status/paging", GetByStatusPagedAsync);
            routeBuilder.MapGet("/by-status/{status}/paging", GetByStatusPagedAsync);

            // Approve or reject request
            routeBuilder.MapPost("/approve-reject", ApproveRejectAsync);

            // DELETE user skill request (only pending requests can be deleted)
            routeBuilder.MapDelete("/{id:guid}", DeleteRequestAsync);

            // Get counts by status
            routeBuilder.MapGet("/counts-by-status", GetCountByStatusAsync);
            // Get approved skills by user
            routeBuilder.MapGet("/approved-by-user/{userProfileId:guid}", GetApprovedSkillsByUserAsync);
            // Get most common skills for chart
            routeBuilder.MapGet("/most-common", GetMostCommonSkillsAsync);
        }

        // ===== CUSTOM APPROVAL WORKFLOW HANDLERS =====

        private static async Task<BaseResponse> CreateRequestAsync(
            [FromBody] CreateUserSkillRequestDTO request,
            [FromServices] IUserSkillBusiness userSkillBusiness)
        {

            return await userSkillBusiness.CreateRequestAsync(request);

        }

        private static async Task<BaseResponse> GetPendingRequestsAsync(
            [FromServices] IUserSkillBusiness userSkillBusiness)
        {

            return await userSkillBusiness.GetPendingRequestsAsync();

        }

        private static async Task<BaseResponse> GetByStatusAsync(
            [FromServices] IUserSkillBusiness userSkillBusiness,
            RequestStatus? status = null)
        {

            return await userSkillBusiness.GetByStatusAsync(status);

        }

        private static async Task<BaseResponse> GetPendingRequestsPagedAsync(
            [FromServices] IUserSkillBusiness userSkillBusiness,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {

            // Validate parameters
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 10;

            return await userSkillBusiness.GetPendingRequestsPagedAsync(pageNumber, pageSize);

        }

        private static async Task<BaseResponse> GetByStatusPagedAsync(
            [FromServices] IUserSkillBusiness userSkillBusiness,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            RequestStatus? status = null)
        {

            // Validate parameters
            if (pageNumber < 1) pageNumber = 1;
            if (pageSize < 1 || pageSize > int.MaxValue) pageSize = int.MaxValue;

            return await userSkillBusiness.GetByStatusPagedAsync(status, pageNumber, pageSize);

        }

        private static async Task<BaseResponse> ApproveRejectAsync(
            [FromBody] ApproveRejectUserSkillDTO request,
            [FromServices] IUserSkillBusiness userSkillBusiness)
        {

            return await userSkillBusiness.ApproveRejectAsync(request);

        }

        private static async Task<BaseResponse> DeleteRequestAsync(
            Guid id,
            [FromServices] IUserSkillBusiness userSkillBusiness)
        {

            return await userSkillBusiness.DeleteRequestAsync(id);

        }

        private static async Task<BaseResponse> GetCountByStatusAsync(
            [FromServices] IUserSkillBusiness userSkillBusiness)
        {

            return await userSkillBusiness.GetCountByStatusAsync();

        }

        private static async Task<BaseResponse> GetApprovedSkillsByUserAsync(
            Guid userProfileId,
            [FromServices] IUserSkillBusiness userSkillBusiness)
        {

            return await userSkillBusiness.GetApprovedSkillsByUserAsync(userProfileId);

        }

        private static async Task<BaseResponse> GetMostCommonSkillsAsync(
            [FromServices] IUserSkillBusiness userSkillBusiness,
            [FromQuery] int count = 10)
        {

            // Validate count parameter
            if (count < 1 || count > 50) count = 10;

            return await userSkillBusiness.GetMostCommonSkillsAsync(count);

        }
    }
}
