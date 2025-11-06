
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.Paging;
using SkillMapping.Shared.DTOs.Users;

namespace SkillMapping.Services.User
{
    public interface IUserBusiness
    {
        public Task<BaseResponse> GetAllAsync();
        public Task<BaseResponse> GetByIdAsync(Guid id);
        public Task<BaseResponse> GetAllPagingAsync(PageParameters pageParameters);
        public Task<BaseResponse> UpdateStatusUserByEmailAsync(string email, bool status);
        public Task<BaseResponse> DeleteAsync(Guid id);
        //Task<BaseResponse> SigninWithGoogleAsync(SigninWithGoogleInput input);

        public Task<BaseResponse> RegisterUserAsync(AddUserInput input);
        public Task<BaseResponse> LoginAsync(LoginInput input);
        public Task<BaseResponse> RenewAccessToken(RefreshRequest input);
        public Task<BaseResponse> RenewPasswordAsync(string code, CreatePasswordInput input);
        public Task<BaseResponse> ChangePasswordAsync(ChangePasswordInput input);

        public Task<BaseResponse> CreateCompanyAndUserAsync(string userEmail, string domainName, Guid? tenantId = null, string? subscriptionName = null);
        public Task<BaseResponse> GetUserByEmailAsync(string email);
        public Task<BaseResponse> AssignRoleToUser(string email, string role);
        public Task<BaseResponse> GetRoleByUserId(string userId);
        public Task<BaseResponse> SendUrlVerify(string email, string provider);
        public Task<BaseResponse> CreatePasswordTokenWithoutSendMail(Guid userId);
        public Task<BaseResponse> checkUserToken(string Code);
        public Task<BaseResponse> HandleVerificationCode(string UserId,string Code);
    }
}
