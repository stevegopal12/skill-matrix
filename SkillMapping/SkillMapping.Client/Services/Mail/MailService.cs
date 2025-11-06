using SkillMapping.Client.Services.Generic;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.Utilities;
using Microsoft.AspNetCore.Components;

namespace SkillMapping.Client.Services.Mail
{
    public class MailService: Service<BaseResponse>, IMailService
    {
        public MailService(IHttpClientFactory httpClientFactory, NavigationManager navigationManager)
            : base(httpClientFactory, navigationManager, "mail")
        {

        }

        public async Task<BaseResponse> CheckUserToken(string code)
        {
            // Add the updateUser as a query parameter in the URL
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/checkUserToken?code={code}";
            var res = await ClientRequest.SendAndGetDataAsync<BaseResponse>(_httpClient, HttpMethod.Get, url, null);
            return res;
        }

        public async Task<BaseResponse> SendMailUserVerify(string email)
        {
            // Add the updateUser as a query parameter in the URL
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/user-verify/?email={email}";
            var res = await ClientRequest.SendAndGetDataAsync<BaseResponse>(_httpClient, HttpMethod.Get, url, null);
            return res;
        }
    }
}
