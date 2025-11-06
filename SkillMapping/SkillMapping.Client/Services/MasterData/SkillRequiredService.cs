using SkillMapping.Client.Services.Generic;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.MasterData;
using SkillMapping.Shared.Utilities;
using SkillMapping.Shared.DTOs.Paging;
using Microsoft.AspNetCore.Components;
using System.Net.Http;

namespace SkillMapping.Client.Services.MasterData
{
    public class SkillRequiredService : Service<SkillRequiredDTO>, ISkillRequiredService
    {
        public SkillRequiredService(IHttpClientFactory httpClientFactory, NavigationManager navigationManager)
        : base(httpClientFactory, navigationManager, "skill-requireds")
        {
        }


        public async Task<IEnumerable<SkillRequiredDTO>> GetSkillRequiredByJobAsync(Guid jobId)
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/by-job/{jobId}";
            var res = await ClientRequest.SendAndGetDataAsync<IEnumerable<SkillRequiredDTO>>(_httpClient, HttpMethod.Get, url, null);
            return res;
        }

        public async Task<ProjectReadinessScoreDTO> GetPercentPassedByJobAsync(Guid jobId)
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/by-job/passed-percent/{jobId}";
            var res = await ClientRequest.SendAndGetDataAsync<ProjectReadinessScoreDTO>(_httpClient, HttpMethod.Get, url, null);
            return res;
        }


    }
}
