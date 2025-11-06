using SkillMapping.Dal.Entities;
using SkillMapping.Repository.Generic;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace SkillMapping.Dal.Repositories.UserTokens
{
    public class UserTokenRepository : Repository<The_UserTokens>, IUserTokenRepository
    {

        public UserTokenRepository(ApplicationDbContext context) : base(context)
        {

        }

        public async Task<The_UserTokens?> GetTokenByCode(string code)
        {
            code = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));
            return await DbSetNoTracking.FirstOrDefaultAsync(token => token.Value.Equals(code));
        }
        public async Task<The_UserTokens?> GetTokenByUserIdAndProvider(Guid userId, string provider)
        {
            return await DbSetNoTracking.FirstOrDefaultAsync(token => token.UserId == userId && token.LoginProvider == provider.ToString() && token.DeletedDate == null);
        }

        public async Task<The_UserTokens?> VerifyTokenAsync(The_User user, string code)
        {
           
            code = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code));
            return await DbSetNoTracking.FirstOrDefaultAsync(token => token.UserId == user.Id && token.Value == code);
        }

        public async Task<The_UserTokens?> GetPowerBIEmbedToken(Guid reportId, string provider)
        {
            return await DbSetNoTracking.FirstOrDefaultAsync(token => token.CreatedBy == reportId && token.LoginProvider == provider.ToString() && token.DeletedDate == null);
        }

    }

}
