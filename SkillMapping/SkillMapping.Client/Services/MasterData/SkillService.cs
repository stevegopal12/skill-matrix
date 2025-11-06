using SkillMapping.Client.Services.Generic;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.MasterData;
using SkillMapping.Shared.Utilities;
using SkillMapping.Shared.DTOs.Paging;
using Microsoft.AspNetCore.Components;

namespace SkillMapping.Client.Services.MasterData
{
    public class SkillService : Service<SkillDTO>, ISkillService
    {
        public SkillService(IHttpClientFactory httpClientFactory, NavigationManager navigationManager)
        : base(httpClientFactory, navigationManager, "skills")
        {
        }
        public async Task<BaseResponse> GetListSkillByCategoryAsync(Guid categoryId)
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/by-category/{categoryId}";
            var res = await ClientRequest.SendAndGetDataAsync<BaseResponse>(_httpClient, HttpMethod.Get, url, null);
            return res;
        }


    }
}
