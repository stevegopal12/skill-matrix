using Microsoft.AspNetCore.Authorization;

namespace SkillMapping.Configuration;
public class ApiAuthorizeAttribute : AuthorizeAttribute
{
    public ApiAuthorizeAttribute(string? role = null)
    {
        if (!string.IsNullOrWhiteSpace(role))
        {
            Roles = role;
        }
    }
}
