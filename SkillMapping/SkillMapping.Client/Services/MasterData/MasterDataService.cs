using SkillMapping.Client.Services.Generic;
using SkillMapping.Shared.DTOs.MasterData;
using SkillMapping.Shared.DTOs.Paging;
using Microsoft.AspNetCore.Components;
using SkillMapping.Shared.Utilities;

namespace SkillMapping.Client.Services.MasterData
{
    public class MasterDataService: Service<MasterDataDTO>,IMasterDataService
    {
        public MasterDataService(IHttpClientFactory httpClientFactory, NavigationManager navigationManager)
        : base(httpClientFactory, navigationManager, "master-data")
        {
        }

        public async Task<List<MasterDataDTO>> GetAllByTypeAsync(int type)
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/type/{type}";
            var res = await ClientRequest.SendAndGetDataAsync<List<MasterDataDTO>>(_httpClient, HttpMethod.Get, url, null);
            return res ?? new List<MasterDataDTO>();
        }


    }
}
