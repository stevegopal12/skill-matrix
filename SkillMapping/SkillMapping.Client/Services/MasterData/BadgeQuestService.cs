using SkillMapping.Client.Services.Generic;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.MasterData;
using SkillMapping.Shared.Utilities;
using Microsoft.AspNetCore.Components;

namespace SkillMapping.Client.Services.MasterData
{
    public class BadgeQuestService : Service<BadgeQuestDTO>, IBadgeQuestService
    {
        public BadgeQuestService(IHttpClientFactory httpClientFactory, NavigationManager navigationManager) : base(httpClientFactory, navigationManager, "badge-quests")
        {
        }

        public async Task<BaseResponse> EnrollBadgeRequestAsync(Guid badgeId)
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/enroll/{badgeId}";
            var res = await ClientRequest.SendAndGetDataAsync<BaseResponse>(_httpClient, HttpMethod.Post, url, null);
            return res;
        }

        public async Task<List<UserBadgeDTO>> GetUserBadgesWithCompletionAsync(Guid userProfileId)
        {
            var url = $"{Constants.INTERNAL_API}/{_endpoint}/user-badges/{userProfileId}";
            var res = await ClientRequest.SendAndGetDataAsync<List<UserBadgeDTO>>(_httpClient, HttpMethod.Get, url, null);
            return res;
        }
    }
}
