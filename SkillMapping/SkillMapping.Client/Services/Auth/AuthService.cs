using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.Users;
using SkillMapping.Shared.Utilities;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SkillMapping.Client.Services.Auth
{
    public class AuthService : IAuthService
    {
        private readonly HttpClient _httpClient;
        private readonly string _endpoint = "user";

        public AuthService(IHttpClientFactory httpClientFactory, NavigationManager navigationManager)
        {
            _httpClient = httpClientFactory.CreateClient("InternalAPI");
            _httpClient.BaseAddress = new Uri(navigationManager.BaseUri);
      
        }

        public async Task<BaseResponse?> RegisterAsync(AddUserInput input)
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/register";
            return await ClientRequest.SendAsJsonAsync<BaseResponse>(_httpClient, HttpMethod.Post, url, input);
        }

        public async Task<BaseResponse?> GetUserByEmailAsync(string email)
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}?email={Uri.EscapeDataString(email)}";
            return await ClientRequest.SendAndGetDataAsync<BaseResponse>(_httpClient, HttpMethod.Get, url, null);
        }

        public async Task<BaseResponse?> CreatePasswordTokenWithoutSendMailAsync(Guid userId)
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/CreatePasswordTokenWithoutSendMail?userId={userId}";
            return await ClientRequest.SendAndGetDataAsync<BaseResponse>(_httpClient, HttpMethod.Get, url, null);
        }

        public async Task<BaseResponse?> RenewPasswordAsync(string code, CreatePasswordInput input)
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/renewPassword?code={Uri.EscapeDataString(code)}";
            return await ClientRequest.SendAsJsonAsync<BaseResponse>(_httpClient, HttpMethod.Post, url, input);
        }

        public async Task<BaseResponse?> LoginAsync(LoginInput input)
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/login";
            var result = await ClientRequest.SendAsJsonAsync<BaseResponse>(_httpClient, HttpMethod.Post, url, input);
            return result;
        }
        public async Task<BaseResponse?> RenewAccessToken(RefreshRequest input)
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/refreshToken";
            var result = await ClientRequest.SendAsJsonAsync<BaseResponse>(_httpClient, HttpMethod.Post, url, input);
            return result;
        }
        public async Task<BaseResponse?> GetAllPagingProfilesAsync(string? search = null, int pageNumber = 1, int pageSize = 10)
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/paging?pageNumber={pageNumber}&pageSize={pageSize}";
            if (!string.IsNullOrWhiteSpace(search))
            {
                url += $"&search={Uri.EscapeDataString(search)}";
            }
            return await ClientRequest.SendAndGetDataAsync<BaseResponse>(_httpClient, HttpMethod.Get, url, null);
        }

        public async Task<BaseResponse?> GetUserAsync(Guid userId)
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/user/{userId}";
            return await ClientRequest.SendAndGetDataAsync<BaseResponse>(_httpClient, HttpMethod.Get, url, null);
        }
    }
}
