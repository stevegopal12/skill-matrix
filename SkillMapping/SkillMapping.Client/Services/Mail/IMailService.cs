using SkillMapping.Client.Services.Generic;
using SkillMapping.Shared.DTOs;

namespace SkillMapping.Client.Services.Mail
{
    public interface IMailService : IService<BaseResponse>
    {
        public Task<BaseResponse> SendMailUserVerify(string email);
        public Task<BaseResponse> CheckUserToken(string code);
    }
}
