
using System.Security.Claims;

namespace SkillMapping.Services.CurrentUsers
{
    public class CurrentUserBusiness : ICurrentUserBusiness
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserBusiness(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string GetCurrentUserId() => _httpContextAccessor?.HttpContext?.User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        public string GetCurrentUserRole() => _httpContextAccessor?.HttpContext?.User.FindFirstValue(ClaimTypes.Role)!;


    }
}
