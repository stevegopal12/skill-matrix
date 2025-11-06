using SkillMapping.Client.Services.Generic;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.UserSkill;
using SkillMapping.Shared.DTOs.Paging;
using SkillMapping.Shared.Enums;
using SkillMapping.Shared.Utilities;
using Microsoft.AspNetCore.Components;
using MudBlazor;

namespace SkillMapping.Client.Services.UserSkill
{
    public class UserSkillService : Service<UserSkillDTO>, IUserSkillService
    {
        public UserSkillService(IHttpClientFactory httpClientFactory, NavigationManager navigationManager)
            : base(httpClientFactory, navigationManager, "user-skills")
        {
        }

        // Create new user skill request
        public async Task<BaseResponse> CreateRequestAsync(CreateUserSkillRequestDTO request)
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/create-request";
            var res = await ClientRequest.SendAsJsonAsync<BaseResponse>(_httpClient, HttpMethod.Post, url, request);
            return res;
        }

        // Get pending requests
        public async Task<IEnumerable<UserSkillDTO>> GetPendingRequestsAsync()
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/pending";
            var res = await ClientRequest.SendAndGetDataAsync<IEnumerable<UserSkillDTO>>(_httpClient, HttpMethod.Get, url, null);
            return res;
        }

        // Get requests by status
        public async Task<IEnumerable<UserSkillDTO>> GetByStatusAsync(RequestStatus? status = null)
        {
            var url = status.HasValue 
                ? $"{Constants.INTERNAL_API}/{_endpoint}/by-status/{status.Value}" 
                : $"{Constants.INTERNAL_API}/{_endpoint}/by-status";
            
            var res = await ClientRequest.SendAndGetDataAsync<IEnumerable<UserSkillDTO>>(_httpClient, HttpMethod.Get, url, null);
            return res;
        }

        // Get pending requests with paging
        public async Task<PagedResult<UserSkillDTO>> GetPendingRequestsPagedAsync(int pageNumber = 1, int pageSize = 10)
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/pending/paging?pageNumber={pageNumber}&pageSize={pageSize}";
            var res = await ClientRequest.SendAndGetDataAsync<PagedResult<UserSkillDTO>>(_httpClient, HttpMethod.Get, url, null);
            return res;
        }

        // Get requests by status with paging
        public async Task<PagedResult<UserSkillDTO>> GetByStatusPagedAsync(RequestStatus? status = null, int pageNumber = 1, int pageSize = 10)
        {
            var url = status.HasValue 
                ? $"{Constants.INTERNAL_API}/{_endpoint}/by-status/{status.Value}/paging?pageNumber={pageNumber}&pageSize={pageSize}"
                : $"{Constants.INTERNAL_API}/{_endpoint}/by-status/paging?pageNumber={pageNumber}&pageSize={pageSize}";
            
            var res = await ClientRequest.SendAndGetDataAsync<PagedResult<UserSkillDTO>>(_httpClient, HttpMethod.Get, url, null);
            return res;
        }

        // Approve or reject request
        public async Task<BaseResponse> ApproveRejectAsync(ApproveRejectUserSkillDTO request)
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/approve-reject";
            var res = await ClientRequest.SendAsJsonAsync<BaseResponse>(_httpClient, HttpMethod.Post, url, request);
            return res;
        }

        // Delete user skill request
        public async Task<BaseResponse> DeleteRequestAsync(Guid id)
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/{id}";
            var res = await ClientRequest.SendAsJsonAsync<BaseResponse>(_httpClient, HttpMethod.Delete, url, null);
            return res;
        }

        public async Task<List<string>> GetCountByStatusAsync()
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/counts-by-status";
            var res = await ClientRequest.SendAndGetDataAsync<List<string>>(_httpClient, HttpMethod.Get, url, null);
            return res;
        }

        // Get approved skills by user
        public async Task<IEnumerable<UserSkillDTO>> GetApprovedSkillsByUserAsync(Guid userProfileId)
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/approved-by-user/{userProfileId}";
            var res = await ClientRequest.SendAndGetDataAsync<IEnumerable<UserSkillDTO>>(_httpClient, HttpMethod.Get, url, null);
            return res ?? new List<UserSkillDTO>();
        }

        // Get most common skills for chart
        public async Task<MostCommonSkillsChartDTO> GetMostCommonSkillsAsync(int count = 10)
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/most-common?count={count}";
            var res = await ClientRequest.SendAndGetDataAsync<MostCommonSkillsChartDTO>(_httpClient, HttpMethod.Get, url, null);
            return res ?? new MostCommonSkillsChartDTO { Labels = new List<string>(), Data = new List<int>() };
        }

        // Management methods
        public async Task<List<UserSkillDTO>> LoadUserSkillsAsync(Guid userProfileId)
        {
            var allSkills = await GetByStatusAsync(null);
            if (allSkills != null && allSkills.Any())
            {
                return allSkills.Where(s => s.UserProfileId == userProfileId).ToList();
            }
            
            return new List<UserSkillDTO>();
        }

    }
}
