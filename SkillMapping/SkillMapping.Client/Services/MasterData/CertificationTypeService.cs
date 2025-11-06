using SkillMapping.Client.Services.Generic;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.MasterData;
using SkillMapping.Shared.Utilities;
using Microsoft.AspNetCore.Components;
using System.Net.Http;

namespace SkillMapping.Client.Services.MasterData
{
    public class CertificationTypeService : Service<CertificationTypeDTO>, ICertificationTypeService
    {
        public CertificationTypeService(IHttpClientFactory httpClientFactory, NavigationManager navigationManager)
        : base(httpClientFactory, navigationManager, "certification-types")
        {
        }
    
    }
}
