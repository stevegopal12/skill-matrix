using SkillMapping.Shared.DTOs;

namespace SkillMapping.Services.Mail
{

    public interface IMailBusiness
    {
        Task<BaseResponse> SendMailVerifyAsync(string email,string callBackUrl, bool? reSend);
        Task<BaseResponse> SendMailResetPasswordAsync(string email, string callBackUrl);
        Task<BaseResponse> SendMailNewPasswordAsync(string email, string callBackUrl);
        Task<BaseResponse> SendMailSysErrForTechTeamAsync(string err);
    }
}
