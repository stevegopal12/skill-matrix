using SkillMapping.Client.Services.Generic;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.MasterData;
using SkillMapping.Shared.DTOs.Paging;
using Microsoft.AspNetCore.Components;
using SkillMapping.Shared.Utilities;

namespace SkillMapping.Client.Services.MasterData
{
    public class RankService : Service<RankDTO>, IRankService
    {
        public RankService(IHttpClientFactory httpClientFactory, NavigationManager navigationManager)
        : base(httpClientFactory, navigationManager, "ranks")
        {
        }

        public async Task<PagedResult<RankDTO>> GetRanksWithFiltersAsync(RankPageParameters pageParameters)
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/paging/filter";
            var res = await ClientRequest.SendAsJsonAsync<PagedResult<RankDTO>>(_httpClient, HttpMethod.Post, url, pageParameters);
            return res;
        }
        public async Task<RankDTO> GetUserRankAsync(Guid profileId)
        {

            var url = $"{Constants.INTERNAL_API}/{_endpoint}/user/{profileId}";
            var res = await ClientRequest.SendAndGetDataAsync<RankDTO>(_httpClient, HttpMethod.Get, url, null);
            return res;
        }

       
    }
}
