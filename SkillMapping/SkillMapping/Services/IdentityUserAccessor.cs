using SkillMapping.Dal.Entities;
using Microsoft.AspNetCore.Identity;

namespace SkillMapping.Services
{
    internal sealed class IdentityUserAccessor(UserManager<The_User> userManager, IdentityRedirectManager redirectManager)
    {
        public async Task<The_User> GetRequiredUserAsync(HttpContext context)
        {
            var user = await userManager.GetUserAsync(context.User);

            if (user is null)
            {
                redirectManager.RedirectToWithStatus("Account/InvalidUser", $"Error: Unable to load user with ID '{userManager.GetUserId(context.User)}'.", context);
            }

            return user;
        }
    }
}
