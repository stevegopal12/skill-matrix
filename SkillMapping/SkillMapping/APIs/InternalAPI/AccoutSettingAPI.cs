using SkillMapping.Services.User;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.Utilities;
using Microsoft.AspNetCore.Mvc;

namespace SkillMapping.APIs.InternalAPI
{
    public class AccoutSettingAPI
    {
        private static string KeyHeader;
        private static string SharedKey;
        public AccoutSettingAPI(WebApplication app)
        {
            KeyHeader = AppConfig.GetAPIKeys("KeyHeader");
            SharedKey = AppConfig.GetAPIKeys("SharedKey");

            var groupInternalApiDemo = app.MapGroup($"{Constants.INTERNAL_API}/accoutSetting");

            groupInternalApiDemo.MapGet("", index); 
            groupInternalApiDemo.MapPost("", post);
            groupInternalApiDemo.MapPost("/get-role", getRoleByUserId);
        }

        public static IResult index()
        {
            return Results.Ok("Hello World");
        }

        public static bool ValidateTechnicalKey(HttpContext context)
        {
            if (context.Request.Headers.TryGetValue(KeyHeader, out var headerValue))
            {
                return string.Equals(headerValue, SharedKey, StringComparison.OrdinalIgnoreCase);
            }
            return false;
        }

        public async Task<BaseResponse> post([FromServices] IUserBusiness userBusiness,
            [FromQuery] string email,
            [FromQuery] string role)
        {
            var response = await userBusiness.AssignRoleToUser(email, role);
            return response;

        }

        public async Task<BaseResponse> getRoleByUserId([FromServices] IUserBusiness userBusiness,
            [FromQuery] string userId)
        {
            var response = await userBusiness.GetRoleByUserId(userId);
            return response;

        }

    }
}
