using SkillMapping.Client.Services.Generic;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.UserProject;
using SkillMapping.Shared.DTOs.Paging;
using SkillMapping.Shared.Utilities;
using Microsoft.AspNetCore.Components;
using Newtonsoft.Json;

namespace SkillMapping.Client.Services.UserProject
{
    public class UserProjectService : Service<UserProjectDTO>, IUserProjectService
    {
        public UserProjectService(IHttpClientFactory httpClientFactory, NavigationManager navigationManager)
            : base(httpClientFactory, navigationManager, "user-project")
        {
        }

        public async Task<BaseResponse> AddUsersToProjectAsync(AddUsersToProjectDTO dto)
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/add-users-to-project";
            var content = new StringContent(JsonConvert.SerializeObject(dto), null, "application/json");
            var res = await ClientRequest.SendAndGetDataAsync<BaseResponse>(_httpClient, HttpMethod.Post, url, content);
            return res;
        }

        public async Task<BaseResponse> RemoveUserFromProjectAsync(Guid userProfileId, Guid projectId)
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/remove-user-from-project/{userProfileId}/{projectId}";
            var res = await ClientRequest.SendAndGetDataAsync<BaseResponse>(_httpClient, HttpMethod.Delete, url, null);
            return res;
        }

        public async Task<PagedResult<ProjectUserDetailDTO>> GetProjectUsersAsync(Guid projectId, int pageNumber = 1, int pageSize = 10)
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/project/{projectId}/users?pageNumber={pageNumber}&pageSize={pageSize}";
            var res = await ClientRequest.SendAndGetDataAsync<PagedResult<ProjectUserDetailDTO>>(_httpClient, HttpMethod.Get, url, null);
            return res;
        }

        public async Task<PagedResult<UserProjectDTO>> GetUserProjectsAsync(Guid userProfileId, int pageNumber = 1, int pageSize = 10)
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/user/{userProfileId}/projects?pageNumber={pageNumber}&pageSize={pageSize}";
            var res = await ClientRequest.SendAndGetDataAsync<PagedResult<UserProjectDTO>>(_httpClient, HttpMethod.Get, url, null);
            return res;
        }

    }
}
