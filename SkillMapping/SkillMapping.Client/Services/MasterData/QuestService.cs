using SkillMapping.Client.Services.Generic;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.MasterData;
using SkillMapping.Shared.Utilities;
using Microsoft.AspNetCore.Components;

namespace SkillMapping.Client.Services.MasterData
{
    public class QuestService : Service<QuestDTO>, IQuestService
    {
        public QuestService(IHttpClientFactory httpClientFactory, NavigationManager navigationManager)
        : base(httpClientFactory, navigationManager, "quests")
        {
        }

        public async Task<List<QuestDTO>?> GetQuestByBadgeIdAsync(Guid badgeId)
        {

            var url = $"{Constants.INTERNAL_API}/{_endpoint}/by-badge/{badgeId}";
            var res = await ClientRequest.SendAndGetDataAsync<List<QuestDTO>>(_httpClient, HttpMethod.Get, url, null);
            return res;
        }
    
    }
}
