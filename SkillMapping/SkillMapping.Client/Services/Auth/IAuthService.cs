using SkillMapping.Client.Services.Generic;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.Employees;
using SkillMapping.Shared.DTOs.Users;

namespace SkillMapping.Client.Services.Auth
{
    public interface IAuthService 
    {
        Task<BaseResponse?> RegisterAsync(AddUserInput input);
        Task<BaseResponse?> GetUserByEmailAsync(string email);
        Task<BaseResponse?> CreatePasswordTokenWithoutSendMailAsync(Guid userId);
        Task<BaseResponse?> RenewPasswordAsync(string code, CreatePasswordInput input);
        Task<BaseResponse?> LoginAsync(LoginInput input);
        Task<BaseResponse?> RenewAccessToken(RefreshRequest input);
        Task<BaseResponse?> GetAllPagingProfilesAsync(string? search = null, int pageNumber = 1, int pageSize = 10);
        Task<BaseResponse?> GetUserAsync(Guid userId);
    }
}
