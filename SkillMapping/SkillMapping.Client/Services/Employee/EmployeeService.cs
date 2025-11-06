using SkillMapping.Client.Services.Generic;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.Employees;
using SkillMapping.Shared.DTOs.Paging;
using Microsoft.AspNetCore.Components;
using SkillMapping.Shared.Utilities;

namespace SkillMapping.Client.Services.Employee
{
    public class EmployeeService : Service<EmployeeDTO>, IEmployeeService
    {
        public EmployeeService(IHttpClientFactory httpClientFactory, NavigationManager navigationManager) 
            : base(httpClientFactory, navigationManager, "employees")
        {
        }

        public async Task<List<EmployeeDTO>> GetUserMatchRequirementByJob(Guid jobId, bool notMatch = false)
        {
            if (notMatch == false)
            {
                var url = $"{Constants.INTERNAL_API}/{_endpoint}/by-job/{jobId}";
                var res = await ClientRequest.SendAndGetDataAsync<List<EmployeeDTO>>(_httpClient, HttpMethod.Get, url, null);
                return res;
            }
            else
            {
                var url = $"{Constants.INTERNAL_API}/{_endpoint}/by-job/{jobId}?notMatch={notMatch}";
                var res = await ClientRequest.SendAndGetDataAsync<List<EmployeeDTO>>(_httpClient, HttpMethod.Get, url, null);
                return res;
            }
        
        }

        public async Task<List<EmployeeDTO>> GetAllEmployeeeSkillByJobAsync(Guid jobId)
        {

            var url = $"{Constants.INTERNAL_API}/{_endpoint}/by-job/get-all/{jobId}";
            var res = await ClientRequest.SendAndGetDataAsync<List<EmployeeDTO>>(_httpClient, HttpMethod.Get, url, null);
            return res;

        }

        public async Task<BaseResponse> GetAllWithProfilesAsync()
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/with-profiles";
            var res = await ClientRequest.SendAndGetDataAsync<BaseResponse>(_httpClient, HttpMethod.Get, url, null);
            return res;
        }

        public async Task<BaseResponse> GetWithProfileByIdAsync(Guid id)
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/with-profile/{id}";
            var res = await ClientRequest.SendAndGetDataAsync<BaseResponse>(_httpClient, HttpMethod.Get, url, null);
            return res;
        }

        public async Task<BaseResponse> GetAllPagingWithProfilesAsync(PageParameters pageParameters)
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/paging/with-profiles?pageNumber={pageParameters.PageNumber}&pageSize={pageParameters.PageSize}";
            var res = await ClientRequest.SendAndGetDataAsync<BaseResponse>(_httpClient, HttpMethod.Get, url, null);
            return res;
        }

        // New method that returns PagedResult directly like MasterData and Job
        public async Task<PagedResult<EmployeeDTO>> GetAllPagingWithProfilesAsync(int pageNumber, int pageSize, bool? isDeleted = null)
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/paging/with-profiles?pageNumber={pageNumber}&pageSize={pageSize}";
            if (isDeleted.HasValue)
            {
                url += $"&isDeleted={isDeleted.Value}";
            }
            var res = await ClientRequest.SendAndGetDataAsync<PagedResult<EmployeeDTO>>(_httpClient, HttpMethod.Get, url, null);
            return res;
        }



        public async Task<PagedResult<EmployeeDTO>> FilterEmployeesAsync(EmployeeFilterDTO filter)
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/filter";
            var res = await ClientRequest.SendAsJsonAsync<PagedResult<EmployeeDTO>>(_httpClient, HttpMethod.Post, url, filter);
            return res;
        }



        public async Task<BaseResponse> GetAllIncludingDeletedAsync()
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/including-deleted";
            var res = await ClientRequest.SendAndGetDataAsync<BaseResponse>(_httpClient, HttpMethod.Get, url, null);
            return res;
        }

        public async Task<BaseResponse> RestoreAsync(Guid id)
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/restore/{id}";
            var res = await ClientRequest.SendAndGetDataAsync<BaseResponse>(_httpClient, HttpMethod.Put, url, null);
            return res;
        }

       
    }
}
