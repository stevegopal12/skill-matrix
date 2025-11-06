using System.Security.Claims;
using SkillMapping.Shared.Enums;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;

namespace SkillMapping.Client.Helper
{
    //Pare claims to use in client app
    public class ClaimHelper
    {
        private readonly AuthenticationStateProvider _authenticationStateProvider;
        private readonly NavigationManager? _navigationManager;

        public ClaimHelper(AuthenticationStateProvider authenticationStateProvider, NavigationManager? navigationManager = null)
        {
            _authenticationStateProvider = authenticationStateProvider;
            _navigationManager = navigationManager;
        }
        public async Task<ClaimsPrincipal> GetUserClaims()
        {
            var authState = await _authenticationStateProvider.GetAuthenticationStateAsync();
            var user = authState.User;
            return user;
        }
        public async Task CheckAndRedirectAsync()
        {
            var user = await GetUserClaims();
            if (user.Identity?.IsAuthenticated == true)
            {
          
                if (_navigationManager != null)
                {
                    var userRole = user.FindFirst(ClaimTypes.Role)?.Value;
                    if (userRole == nameof(UserRole.SuperAdmin))
                    {
                        //navigate to correct role
                        
                    }
                    else
                    {
                        //navigate to forbiden page role
                        
                    }
                }
            }
        }
        public async Task<Guid> GetUserIdAsync()
        {
            var user = await GetUserClaims();
            var userStringId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userStringId))
            {
                throw new InvalidOperationException("User ID not found in claims.");
            }
            if (!Guid.TryParse(userStringId, out var userId))
            {
                throw new InvalidOperationException("Invalid User ID format.");
            }
            return userId;
        }

        public async Task<string> GetUserNameAsync()
        {
            var user = await GetUserClaims();
            var userName = user.FindFirst(ClaimTypes.Name)?.Value;
            return userName;
        }
        public async Task<string> GetUserRoleAsync()
        {
            var user = await GetUserClaims();
            var userRole = user.FindFirst(ClaimTypes.Role)?.Value;
            return userRole;
        }

    }

}
