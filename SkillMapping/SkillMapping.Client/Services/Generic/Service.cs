
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.Paging;
using SkillMapping.Shared.Utilities;
using Microsoft.AspNetCore.Components;
using Newtonsoft.Json;
using System.IdentityModel.Tokens.Jwt;
using System.Linq.Expressions;
using System.Net.Http.Json;

namespace SkillMapping.Client.Services.Generic
{

    public class Service<T> : IService<T> where T : class
    {
        private readonly NavigationManager _navigationManager;
        private readonly IHttpClientFactory _httpClientFactory;
        public readonly string _endpoint;
        public readonly HttpClient _httpClient;
      
        public Service(IHttpClientFactory httpClientFactory, NavigationManager navigationManager, string endpoint)
        {
            _httpClientFactory = httpClientFactory;
            _endpoint = endpoint;
            _navigationManager = navigationManager;
            _httpClient = CreateClient();
        }

        protected HttpClient CreateClient()
        {
            var path = _navigationManager.Uri;
            var uriBuilder = new UriBuilder(path);

            var client = _httpClientFactory.CreateClient("API");
            client.BaseAddress = uriBuilder.Uri;
            client.Timeout = TimeSpan.FromMinutes(10); // Increase timeout
            return client;
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}";
            var res = await ClientRequest.SendAndGetDataAsync<IEnumerable<T>>(_httpClient, HttpMethod.Get, url, null);
            return res;
        }

        public async Task<PagedResult<T>> GetAllPagingAsync(int pageNumber, int pageSize, string? search = null, bool? isDeleted = null)
        {
            string url = $"{Constants.INTERNAL_API}/{_endpoint}/paging?pageNumber={pageNumber}&pageSize={pageSize}";
            
            if (!string.IsNullOrWhiteSpace(search))
            {
                url += $"&search={Uri.EscapeDataString(search)}";
            }
            
            if (isDeleted.HasValue)
            {
                url += $"&isDeleted={isDeleted.Value.ToString().ToLower()}";
            }
            
            var res = await ClientRequest.SendAndGetDataAsync<PagedResult<T>>(_httpClient, HttpMethod.Get, url, null);
            return res;
        }

        public async Task<T> GetByIdAsync(Guid id)
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/{id}";
            var res = await ClientRequest.SendAndGetDataAsync<T>(_httpClient, HttpMethod.Get, url, null);
            return res;
        }

        public async Task<T> GetByIdIntAsync(int id)
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/{id}";
            var res = await ClientRequest.SendAndGetDataAsync<T>(_httpClient, HttpMethod.Get, url, null);
            return res;
        }

        public async Task<BaseResponse> AddAsync(T entity)
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}";
            var res = await ClientRequest.SendAsJsonAsync<BaseResponse>(_httpClient, HttpMethod.Post, url, entity);
            return res;
        }

        public async Task<BaseResponse> UpdateAsync(T entity, Guid id)
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/{id}";
            var res = await ClientRequest.SendAsJsonAsync<BaseResponse>(_httpClient, HttpMethod.Put, url, entity);
            return res;
        }

        public async Task<BaseResponse> UpdateAsync(T entity, int id)
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/{id}";
            var res = await ClientRequest.SendAsJsonAsync<BaseResponse>(_httpClient, HttpMethod.Put, url, entity);
            return res;
        }

        public async Task<BaseResponse> DeleteAsync(Guid id)
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/{id}";
            var res = await ClientRequest.SendAndGetDataAsync<BaseResponse>(_httpClient, HttpMethod.Delete, url, null);
            return res;
        }

        public async Task<BaseResponse> DeleteAsync(int id)
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/{id}";
            var res = await ClientRequest.SendAndGetDataAsync<BaseResponse>(_httpClient, HttpMethod.Delete, url, null);
            return res;
        }

        public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
        {
            var allItems = await GetAllAsync();
            return allItems.AsQueryable().Where(predicate).ToList();
        }
        public async Task SendMailError(string err)
        {
            var urlSendErrorMailAPI = $"{Constants.INTERNAL_API}/mail/sendError";
            ErrorRequest error = new ErrorRequest();
            error.Error = err;
            var content = new StringContent(JsonConvert.SerializeObject(error), null, "application/json");
            var resSendMail = await ClientRequest.SendAndGetDataAsync<BaseResponse>(_httpClient, HttpMethod.Post, urlSendErrorMailAPI, content);
        }
        // ==== methods for "Except IsDeleted" ====
        public async Task<BaseResponse> RestoreAsync(Guid id)
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/restore/{id}";
            var res = await ClientRequest.SendAsJsonAsync<BaseResponse>(_httpClient, HttpMethod.Put, url, null);
            return res;
        }
        public async Task<IEnumerable<T>> GetAllExceptIsDeletedAsync()
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/except-deleted";
            var res = await ClientRequest.SendAndGetDataAsync<IEnumerable<T>>(_httpClient, HttpMethod.Get, url, null);
            return res;
        }

        public async Task<T> GetByIdExceptIsDeletedAsync(Guid id)
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/except-deleted/{id}";
            var res = await ClientRequest.SendAndGetDataAsync<T>(_httpClient, HttpMethod.Get, url, null);
            return res;
        }

        public async Task<BaseResponse> DeleteExceptIsDeletedAsync(Guid id)
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/except-deleted/{id}";
            var res = await ClientRequest.SendAndGetDataAsync<BaseResponse>(_httpClient, HttpMethod.Delete, url, null);
            return res;
        }

        public async Task<PagedResult<T>> GetAllPagingExceptIsDeletedAsync(int pageNumber, int pageSize, string? search = null)
        {
            string searchParams = !string.IsNullOrWhiteSpace(search) ? $"&search={search}" : "";
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/paging/except-deleted?pageNumber={pageNumber}&pageSize={pageSize}{searchParams}";
            var res = await ClientRequest.SendAndGetDataAsync<PagedResult<T>>(_httpClient, HttpMethod.Get, url, null);
            return res;
        }
    }
}
