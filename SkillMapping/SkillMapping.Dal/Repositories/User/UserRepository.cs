using SkillMapping.Dal.Entities;
using SkillMapping.Dal.Repositories.Role;
using SkillMapping.Dal.Repositories.UserRoles;
using SkillMapping.Repository.Generic;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace SkillMapping.Dal.Repositories.User
{
    public class UserRepository : Repository<The_User>, IUserRepository
    {
        private readonly UserManager<The_User> _userManager;

        private readonly SignInManager<The_User> _signInManager;
        private readonly IRoleRepository _roleRepository;
        private readonly IUserStore<The_User> _userStore;
        private readonly IUserRoleRepository _userRoleRepository;

        public UserRepository(
            ApplicationDbContext dbContext,
            UserManager<The_User> userManager,
            SignInManager<The_User> signInManager,
            IRoleRepository roleRepository,
            IUserRoleRepository userRoleRepository,
            IUserStore<The_User> userStore) : base(dbContext)
        {
            _userManager = userManager;
            _roleRepository = roleRepository;
            _signInManager = signInManager;
            _userRoleRepository = userRoleRepository;
            _userStore = userStore;
        }

        public async Task<IdentityResult> ChangePasswordAsync(The_User user, string currentPassword, string newPassword)
        {
            return await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);
        }

        public async Task<bool> CheckExistUserNameAsync(string userName)
        {
            return await _userManager.Users.AnyAsync(x => x.UserName == userName);
        }

        public async Task<bool> CheckExistEmailAsync(string email)
        {
            return await _userManager.Users.AnyAsync(x => x.Email == email);
        }

        public async Task<bool> CheckExistPhoneNumberAsync(string phoneNumber)
        {
            return await _userManager.Users.AnyAsync(x => x.PhoneNumber == phoneNumber);
        }

        private The_User CreateUser()
        {
            try
            {
                return Activator.CreateInstance<The_User>();
            }
            catch
            {
                throw new InvalidOperationException($"Can't create an instance of '{nameof(The_User)}'. " +
                    $"Ensure that '{nameof(The_User)}' is not an abstract class and has a parameterless constructor.");
            }
        }

        private IUserEmailStore<The_User> GetEmailStore()
        {
            if (!_userManager.SupportsUserEmail)
            {
                throw new NotSupportedException("The default UI requires a user store with email support.");
            }
            return (IUserEmailStore<The_User>)_userStore;
        }

        public async Task<IdentityResult> CreateAsync(The_User input, string password)
        {
            var user = CreateUser();
            await _userStore.SetUserNameAsync(user, input.Email, CancellationToken.None);
            var emailStore = GetEmailStore();
            await emailStore.SetEmailAsync(user, input.Email, CancellationToken.None);
            user.IsActive = true;
            //user.ModifiedDate = DateTime.Now;

            return await _userManager.CreateAsync(user, password);
        }

        public async Task<IdentityResult> RenewPasswordAsync(The_User user, string password)
        {
            using (var transaction = await _dbContext.Database.BeginTransactionAsync())
            {
                try
                {
                    // Remove current password
                    var removeResult = await _userManager.RemovePasswordAsync(user);
                    if (!removeResult.Succeeded)
                    {
                        throw new InvalidOperationException("Failed to remove existing password.");
                    }
                    // Add new password
                    var addResult = await _userManager.AddPasswordAsync(user, password);
                    if (!addResult.Succeeded)
                    {
                        throw new InvalidOperationException("Failed to add new password.");
                    }
                    await transaction.CommitAsync();

                    return addResult; 
                }
                catch (Exception ex)
                {
                    // Rollback the transaction in case of any error
                    await transaction.RollbackAsync();
                    throw new InvalidOperationException("Error renewing password", ex);
                }
            }
        }
        public async Task<The_User?> GetUserByEmailAsync(string email)
        {
            return await _dbContext.Users.FirstOrDefaultAsync(x => x.IsActive == true && x.Email == email);
        }

        public async Task<The_User?> GetUserByPhoneAsync(string phoneNumber)
        {
            return await _dbContext.Users.FirstOrDefaultAsync(x => x.PhoneNumber == phoneNumber);
        }

        public async Task<The_User?> GetUserByUsernameAsync(string username)
        {
            return await _dbContext.Users.AsNoTracking().FirstOrDefaultAsync(x => x.IsActive && x.UserName == username);
        }

        public async Task<List<string>> GetUserRoleAsync(The_User user)
        {
            var response = await _userManager.GetRolesAsync(user);

            return response.ToList();
        }

        public Task<SignInResult> LoginAsync(string username, string password, bool rememberMe, bool lockoutOnFailure)
        {
            return _signInManager.PasswordSignInAsync(username, password, rememberMe, lockoutOnFailure);
        }

        public async Task<IdentityResult> AsignUserRole(The_User user, string role)
        {
            try
            {
                await _userRoleRepository.DeleteAllByUserIdAsync(user.Id);
                return await _userManager.AddToRoleAsync(user, role);
                //if (!string.IsNullOrEmpty(role) && role == "superadmin")
                //{

                //}
                //else
                //{
                //    return await _userManager.AddToRoleAsync(user, role);
                //}

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public async Task<string> GenerateEmailConfirmationTokenAsync(The_User user)
        {
            var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
            return code;
        }

       
    }
}
