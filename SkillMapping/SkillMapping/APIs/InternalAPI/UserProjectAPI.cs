using SkillMapping.Configuration;
using SkillMapping.Services.UserProject;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.UserProject;
using SkillMapping.Shared.DTOs.Paging;
using Microsoft.AspNetCore.Mvc;
using SkillMapping.Shared.Utilities;

namespace SkillMapping.APIs.InternalAPI
{
    public class UserProjectAPI
    {
        public UserProjectAPI(WebApplication app)
        {
            var routeBuilder = app.MapGroup($"{Constants.INTERNAL_API}/user-project");
            //.WithMetadata(new ApiAuthorizeAttribute());

            // GET all user projects
            routeBuilder.MapGet("/", GetAllAsync);

            // GET user project by id
            routeBuilder.MapGet("/{id:guid}", GetByIdAsync);

            // CREATE new user project
            routeBuilder.MapPost("/", CreateAsync);

            // UPDATE existing user project
            routeBuilder.MapPut("/{id:guid}", UpdateAsync);

            // DELETE user project by id
            routeBuilder.MapDelete("/{id:guid}", DeleteAsync);

            // Paging user projects
            routeBuilder.MapGet("/paging", GetAllPagingAsync);

            // ------------------------------
            // Custom endpoints
            // ------------------------------

            // Add multiple users to project
            routeBuilder.MapPost("/add-users-to-project", AddUsersToProjectAsync);

            // Remove user from project
            routeBuilder.MapDelete("/remove-user-from-project/{userProfileId:guid}/{projectId:guid}", RemoveUserFromProjectAsync);

        // Get all users in a project with details (with pagination)
        routeBuilder.MapGet("/project/{projectId:guid}/users", GetProjectUsersAsync);

        // Get all projects for a user (with pagination)
        routeBuilder.MapGet("/user/{userProfileId:guid}/projects", GetUserProjectsAsync);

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

        // ===== CUSTOM ENDPOINT HANDLERS =====
        private static async Task<BaseResponse> AddUsersToProjectAsync(
            [FromBody] AddUsersToProjectDTO dto,
            [FromServices] IUserProjectBusiness userProjectBusiness)
        {
            return await userProjectBusiness.AddUsersToProjectAsync(dto);
        }

        private static async Task<BaseResponse> RemoveUserFromProjectAsync(
            Guid userProfileId,
            Guid projectId,
            [FromServices] IUserProjectBusiness userProjectBusiness)
        {
            return await userProjectBusiness.RemoveUserFromProjectAsync(userProfileId, projectId);
        }

        private static async Task<BaseResponse> GetProjectUsersAsync(
            Guid projectId,
            [FromServices] IUserProjectBusiness userProjectBusiness,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            var pageParameters = new PageParameters { PageNumber = pageNumber, PageSize = pageSize };
            return await userProjectBusiness.GetProjectUsersAsync(projectId, pageParameters);
        }

        private static async Task<BaseResponse> GetUserProjectsAsync(
            Guid userProfileId,
            [FromServices] IUserProjectBusiness userProjectBusiness,
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10)
        {
            var pageParameters = new PageParameters { PageNumber = pageNumber, PageSize = pageSize };
            return await userProjectBusiness.GetUserProjectsAsync(userProfileId, pageParameters);
        }

        // ===== EXCEPT DELETED HANDLERS =====
        private static async Task<BaseResponse> GetAllExceptDeletedAsync(
            [FromServices] IUserProjectBusiness userProjectBusiness)
        {
            return await userProjectBusiness.GetAllExceptIsDeletedAsync();
        }

        private static async Task<BaseResponse> GetByIdExceptDeletedAsync(
            Guid id,
            [FromServices] IUserProjectBusiness userProjectBusiness)
        {
            return await userProjectBusiness.GetByIdExceptIsDeletedAsync(id);
        }

        private static async Task<BaseResponse> DeleteExceptDeletedAsync(
            Guid id,
            [FromServices] IUserProjectBusiness userProjectBusiness)
        {
            return await userProjectBusiness.DeleteExceptIsDeletedAsync(id);
        }

        private static async Task<BaseResponse> GetAllPagingExceptDeletedAsync(
            [FromQuery] int pageNumber,
            [FromQuery] int pageSize,
            [FromServices] IUserProjectBusiness userProjectBusiness)
        {
            var pageParameters = new PageParameters { PageNumber = pageNumber, PageSize = pageSize };
            return await userProjectBusiness.GetAllPagingExceptIsDeletedAsync(pageParameters);
        }

        // ===== STANDARD CRUD HANDLERS =====
        private static async Task<BaseResponse> GetAllPagingAsync(
            [FromQuery] int pageNumber,
            [FromQuery] int pageSize,
            [FromServices] IUserProjectBusiness userProjectBusiness)
        {
            var pageParameters = new PageParameters { PageNumber = pageNumber, PageSize = pageSize };
            return await userProjectBusiness.GetAllPagingAsync(pageParameters);
        }

        private static async Task<BaseResponse> GetAllAsync([FromServices] IUserProjectBusiness userProjectBusiness)
        {
            return await userProjectBusiness.GetAllAsync();
        }

        private static async Task<BaseResponse> GetByIdAsync(Guid id, [FromServices] IUserProjectBusiness userProjectBusiness)
        {
            return await userProjectBusiness.GetByIdAsync(id);
        }

        private static async Task<BaseResponse> CreateAsync([FromBody] UserProjectDTO userProjectDto, [FromServices] IUserProjectBusiness userProjectBusiness)
        {
            return await userProjectBusiness.CreateAsync(userProjectDto);
        }

        private static async Task<BaseResponse> UpdateAsync(Guid id, [FromBody] UserProjectDTO userProjectDto, [FromServices] IUserProjectBusiness userProjectBusiness)
        {
            userProjectDto.Id = id;
            return await userProjectBusiness.UpdateAsync(userProjectDto);
        }

        private static async Task<BaseResponse> DeleteAsync(Guid id, [FromServices] IUserProjectBusiness userProjectBusiness)
        {
            return await userProjectBusiness.DeleteAsync(id);
        }
    }
}
