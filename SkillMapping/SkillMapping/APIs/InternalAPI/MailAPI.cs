using SkillMapping.Services.Mail;
using SkillMapping.Services.User;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.Utilities;
using Microsoft.AspNetCore.Mvc;

namespace SkillMapping.APIs.InternalAPI
{
    public class MailAPI
    {
        public MailAPI(WebApplication app)
        {
            var routeBuilder = app.MapGroup($"{Constants.INTERNAL_API}/mail");

            routeBuilder.MapGet("", SendMailToUser);
            routeBuilder.MapGet("/verify", HandleVerifyMail);
            routeBuilder.MapGet("/checkUserToken", CheckUserToken);
            routeBuilder.MapPost("/sendError", SendMailError);
        }

        private static async Task<BaseResponse> SendMailToUser(string email,string provider, [FromServices] IUserBusiness userBusiness)
        {
            var response = await userBusiness.SendUrlVerify(email,provider);
            return response;
        }
        private static async Task<BaseResponse> HandleVerifyMail(string? userId, string? code, [FromServices] IUserBusiness userBusiness)
        {
            var response = await userBusiness.HandleVerificationCode(userId,code);
            return response;
        }
        private static async Task<BaseResponse> SendMailError([FromBody] ErrorRequest request, [FromServices] IMailBusiness mailBusiness)
        {
            var response = await mailBusiness.SendMailSysErrForTechTeamAsync(request.Error);
            return response;
        }
        private static async Task<BaseResponse> CheckUserToken(string? code, [FromServices] IUserBusiness userBusiness)
        {
            var response = await userBusiness.checkUserToken(code);
            return response;
        }

    }
}
