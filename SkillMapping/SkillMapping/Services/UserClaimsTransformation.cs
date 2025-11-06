
using SkillMapping.Dal.Entities;
using SkillMapping.Services.CurrentUsers;

using SkillMapping.Services.User;
using Microsoft.AspNetCore.Authentication;
using MudBlazor.Extensions;
using System.Security.Claims;

namespace SkillMapping.Services
{

    public class UserClaimsTransformation : IClaimsTransformation
    {

        private readonly IUserBusiness _userService;
        private readonly ICurrentUserBusiness _currentUserService;

        public UserClaimsTransformation(IUserBusiness userService, ICurrentUserBusiness currentUserBusiness)
        {
            _userService = userService;
            _currentUserService = currentUserBusiness;
        }
        public async Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
        {

            ClaimsIdentity claimsIdentity = new ClaimsIdentity();

            var userIdClaim = principal.FindFirst("UserId")?.Value;
            if (!string.IsNullOrEmpty(userIdClaim) && Guid.TryParse(userIdClaim, out var userId))
            {
                var user = await _userService.GetByIdAsync(userId);
            
            }

            //var userId = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            //if (!string.IsNullOrEmpty(userId))
            //{
            //    var user = await _userService.GetByIdAsync(Guid.Parse(userId));

            //    var userData = user.Data.As<The_User>();
            //    if (userData != null)
            //    {

            //    }
            //}

            principal.AddIdentity(claimsIdentity);

            return principal;
        }

    }
}
