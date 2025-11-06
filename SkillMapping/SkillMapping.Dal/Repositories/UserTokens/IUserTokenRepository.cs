using SkillMapping.Dal.Entities;
using SkillMapping.Repository.Generic;

namespace SkillMapping.Dal.Repositories.UserTokens
{
    public interface IUserTokenRepository : IRepository<The_UserTokens>
    {
        public Task<The_UserTokens?> VerifyTokenAsync(The_User user, string code);
        public Task<The_UserTokens?> GetTokenByUserIdAndProvider(Guid userId, string provider);
        public Task<The_UserTokens?> GetTokenByCode(string code);
        public Task<The_UserTokens?> GetPowerBIEmbedToken(Guid reportId, string provider);
    }
}
