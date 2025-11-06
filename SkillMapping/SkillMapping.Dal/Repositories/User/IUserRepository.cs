using SkillMapping.Dal.Entities;
using SkillMapping.Repository.Generic;
using Microsoft.AspNetCore.Identity;

namespace SkillMapping.Dal.Repositories.User
{
    public interface IUserRepository : IRepository<The_User>
    {
        public Task<bool> CheckExistUserNameAsync(string userName);
        public Task<bool> CheckExistEmailAsync(string email);
        public Task<bool> CheckExistPhoneNumberAsync(string phoneNumber);
        public Task<IdentityResult> CreateAsync(The_User identityUser, string password);
        public Task<IdentityResult> RenewPasswordAsync(The_User user, string password);
        public Task<SignInResult> LoginAsync(string username, string password, bool rememberMe, bool lockoutOnFailure);
        public Task<The_User?> GetUserByUsernameAsync(string username);
        public Task<The_User?> GetUserByEmailAsync(string email);
        public Task<The_User?> GetUserByPhoneAsync(string phoneNumber);
        public Task<List<string>> GetUserRoleAsync(The_User user);
        public Task<IdentityResult> ChangePasswordAsync(The_User user, string currentPassword, string newPassword);
        public Task<IdentityResult> AsignUserRole(The_User user, string role);
        public Task<string> GenerateEmailConfirmationTokenAsync(The_User user);
    }
}
