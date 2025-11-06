using SkillMapping.Dal.Entities;
using SkillMapping.Dal.Repositories.Role;
using SkillMapping.Dal.Repositories.User;
using SkillMapping.Dal.Repositories.UserRoles;
using SkillMapping.Dal.Repositories.UserTokens;
using SkillMapping.Helpers;
using SkillMapping.Services.CurrentUsers;
//using Microsoft.Graph.Models;
using SkillMapping.Services.Mail;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.DTOs.Paging;
using SkillMapping.Shared.DTOs.Users;
using SkillMapping.Shared.Enums;
using SkillMapping.Shared.Utilities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.IdentityModel.Tokens;
using OfficeOpenXml.FormulaParsing.LexicalAnalysis;
using System.IdentityModel.Tokens.Jwt;
using System.Linq.Expressions;
using System.Net;
using System.Security.Claims;
using System.Text;
using System.Transactions;
using System.Web;

namespace SkillMapping.Services.User
{
    public class UserBusiness : BaseBusiness, IUserBusiness
    {
        private readonly IUserRepository _userRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly IUserRoleRepository _userRoleRepository;
        private readonly IMailBusiness _mailBusiness;
        private readonly IUserTokenRepository _userTokenRepository;
        private ILogger<UserBusiness> _logger;
        //private readonly ApiAuth _apiAuth;
   
        private readonly IConfiguration _configuration;
        private readonly IHttpContextAccessor _accessor;

        public UserBusiness(
            ICurrentUserBusiness currentUserBusiness,
            IUserRepository userRepository,
            IRoleRepository roleRepository,
            IUserRoleRepository userRoleRepository,
            IUserTokenRepository userTokenRepository,
            IMailBusiness mailBusiness,
            IConfiguration configuration,
            IHttpContextAccessor accessor, ILogger<UserBusiness> logger
        ) : base(currentUserBusiness, logger)
        {
            _userRepository = userRepository;
            _roleRepository = roleRepository;
            _userRoleRepository = userRoleRepository;
            _userTokenRepository = userTokenRepository;
            _mailBusiness = mailBusiness;
            _configuration = configuration;
            _accessor = accessor;
            _logger = logger;
        }

        public async Task<BaseResponse> CreateCompanyAndUserAsync(string userEmail, string domainName, Guid? tenantId = null, string? subscriptionName = null)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(userEmail))
                {
                    return DataNullResponse();
                }
                if (string.IsNullOrWhiteSpace(domainName))
                {
                    return DataNullResponse();
                }
                var findUser = await _userRepository.FindAsync(x => x.Email != null && x.Email.Equals(userEmail));
                if (findUser.Any())
                {
                    var selectedUser = findUser.FirstOrDefault();
                    if (selectedUser != null && selectedUser.IsActive) {
                        return BadRequestResponse("user_ERR_DUPLICATE");
                    }
                    else
                    {
                        return BadRequestResponse("email_COM_ERR_USER_BLOCKED");
                    }

                }
                bool isAllowMultipleUser = bool.Parse(AppConfig.GetAppSettings("AllowMultipleUser"));
                
                The_User user = new()
                {
                    Email = userEmail,
                    NormalizedEmail = userEmail.ToUpper(),
                    UserName = userEmail,
                    NormalizedUserName = userEmail.ToUpper(),
                    EmailConfirmed = false,
                    SecurityStamp = Guid.NewGuid().ToString().ToUpper(),
                };
                // create a new user belongs to tenant
                await _userRepository.AddAsync(user);
                var asignRoleResult = await AssignRoleToUser(userEmail, "User");
                if (asignRoleResult.StatusCode == 200)
                {
                    // Send out an email verify to the User
                    var mailResponse = await SendUrlVerify(userEmail, "UserVerify");
                    if (mailResponse.StatusCode != 200) {
                        //return BadRequestResponse("An error occurred while sending the email. Please contact support at support@skillmapping.com.");
                        return BadRequestResponse("user_ERR_SEND_MAIL");
                       
                    }
                    return SuccessResponse(message: $"USER{Constants.SUCCESS_CREATE}");
                }
                //return BadRequestResponse(asignRoleResult.Message.ToString() ?? "");
                return BadRequestResponse("user_ERR_ASIGN_ROLE");
            }
            catch (Exception ex)
            {
                if (ex.Message.Equals("user_ERR_DUPLICATE"))
                {
                    return BadRequestResponse(ex.Message);
                }
                return CatchErrorResponse(ex);

            }
        }
        public async Task<BaseResponse> GetAllPagingAsync(PageParameters pageParameters)
        {
            try
            {
                Expression<Func<The_User, bool>> filter = q => true;


                if (!string.IsNullOrWhiteSpace(pageParameters.Search))
                {
                    string searchTerm = pageParameters.Search.ToLower();
                    filter = q => q.Email.ToString().Contains(searchTerm);
                                

                }
                else
                {
                    filter = null;
                }


                var result = await _userRepository.GetPagedAsync(filter,
                              q => q.OrderByDescending(v => v.Id),
                              pageParameters.PageNumber,
                              pageParameters.PageSize
                          );

                return SuccessResponse(result);


            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex);
            }
        }
       
        public async Task<BaseResponse> DeleteAsync(Guid id)
        {
            try
            {
                var user = await _userRepository.GetByIdAsync(id);

                if (user == null)
                    return NotFoundResponse("user" + Constants.NOT_FOUND_DATA);

                await _userRepository.DeleteAsync(user);

                return SuccessResponse();
            }
            catch (Exception ex) { 
                return CatchErrorResponse(ex);
            }
        }

        public async Task<BaseResponse> GetAllAsync()
        {
            var query = await _userRepository.GetAllAsync();
            return SuccessResponse(query);
        }

        public async Task<BaseResponse> GetByIdAsync(Guid id)
        {
            var query = await _userRepository.GetByIdAsync(id);
            return SuccessResponse(query);
        }

        public async Task<BaseResponse> GetUserByEmailAsync(string email)
        {
            var user = await _userRepository.GetUserByEmailAsync(email);
            if (user == null)
            {
                return NotFoundResponse("email" + Constants.NOT_FOUND_DATA);
            }
            else if (user.PasswordHash == null)
            {
                return SuccessResponse(user, "email_" + Constants.USER_MISSING_PASSWORD);
            }
            else if(user.IsActive == false)
            {
                return SuccessResponse(user, "email_" + Constants.USER_BLOCKED);
            }
            return SuccessResponse(user);
        }
        public async Task<BaseResponse> AssignRoleToUser(string email, string role)
        {
            try
            {
                The_User? _User = new The_User();
                if (string.IsNullOrEmpty(email))
                {
                    return BadRequestResponse($"User({email}):{Constants.DATA_NULL}");
                }
                _User = await _userRepository.GetUserByEmailAsync(email);
                if (_User == null)
                {
                    return BadRequestResponse($"User({email}):{Constants.DATA_NULL}");
                }
                if (string.IsNullOrEmpty(role))
                {
                    return NotFoundResponse($"Role({role}):{Constants.DATA_NULL}");
                }
                var roleU = await _roleRepository.GetRoleIdByName(role);
                if (roleU == null)
                {
                    return NotFoundResponse($"Role({role}):{Constants.DATA_NULL}");
                }

                var user = await _userRepository.AsignUserRole(_User, role);

                return SuccessResponse(Constants.SUCCESS_CREATE);
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex.InnerException ?? ex);
            }
        }

        public async Task<BaseResponse> GetRoleByUserId(string userId)
        {
            var data = await _userRoleRepository.GetRolesByUserIdAsync(userId);
            return SuccessResponse(data);
        }
        // created Create Password token without send mail
        public async Task<BaseResponse> CreatePasswordTokenWithoutSendMail(Guid userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);

            if (user == null)
                return NotFoundResponse("user" + Constants.NOT_FOUND_DATA);

            var code = await _userRepository.GenerateEmailConfirmationTokenAsync(user);
            try
            {
                UserTokenDTO tokenRes = new UserTokenDTO();
                The_UserTokens? token = await _userTokenRepository.GetTokenByUserIdAndProvider(user.Id, LoginProvider.UserCreatePassword.ToString());
                if (token == null)
                {

                    The_UserTokens _UserTokens = new ()
                    {
                        UserId = user.Id,
                        LoginProvider = LoginProvider.UserCreatePassword.ToString(),
                        Name = DateTimeOffset.Now.UtcDateTime.ToString("yyyyMMddHHmmss") + "_" + LoginProvider.UserCreatePassword.ToString(),
                        Value = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code)),
                        Id = Guid.NewGuid().ToString(),
                        CreatedDate = DateTimeOffset.Now.UtcDateTime,
                        CreatedBy = user.Id,
                        ModifiedDate = DateTimeOffset.Now.UtcDateTime,
                        ModifiedBy = user.Id
                    };
                    await _userTokenRepository.AddAsync(_UserTokens);

                    tokenRes.Code = code;
                    tokenRes.UserId = user.Id;
                    return SuccessResponse(tokenRes);
                }
                else // resend
                {

                    token.ModifiedDate = DateTimeOffset.Now.UtcDateTime;
                    token.DeletedDate = DateTimeOffset.Now.UtcDateTime;
                    //token.ModifiedBy = user.Id;
                    // we need to update deletedate for old token BECAUSE we verify token valid with ModifiedDate and token used with ModifiedDate and ModifiedBy has value
                    await _userTokenRepository.UpdateAsync(token);
                    // after that we create new token


                    The_UserTokens _UserTokens = new ()
                    {
                        UserId = user.Id,
                        LoginProvider = LoginProvider.UserCreatePassword.ToString(),
                        Name = DateTimeOffset.Now.UtcDateTime.ToString("yyyyMMddHHmmss") + "_" + LoginProvider.UserCreatePassword.ToString(),
                        Value = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code)),
                        Id = Guid.NewGuid().ToString(),
                        CreatedDate = DateTimeOffset.Now.UtcDateTime,
                        CreatedBy = user.Id,
                        ModifiedDate = DateTimeOffset.Now.UtcDateTime,
                        ModifiedBy = user.Id
                    };
                    await _userTokenRepository.AddAsync(_UserTokens);

                    tokenRes.Code = code;
                    tokenRes.UserId = user.Id;
                    return SuccessResponse(tokenRes);
                }
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex.InnerException ?? ex);
            }
        }
        //resent new token 
        public async Task<BaseResponse> SendUrlVerify(string email, string provider)
        {
            var user = await _userRepository.GetUserByEmailAsync(email);

            if (user == null)
                return NotFoundResponse("user" + Constants.NOT_FOUND_DATA);
            // Parse provider string to enum
            if (!Enum.TryParse<LoginProvider>(provider, true, out var parsedProvider))
            {
                return BadRequestResponse("provider" + Constants.NOT_FOUND_DATA);
            }
            string loginProvider = parsedProvider.ToString();

            var code = await _userRepository.GenerateEmailConfirmationTokenAsync(user);
            try
            {
                //using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
                //{
                    bool resent;
                    string path = _accessor.HttpContext?.Request.Host.Value!;
                    switch (provider)
                    {
                        case nameof(LoginProvider.UserVerify):
                            path = path + "/User/EmailConfirm";
                            break;
                        case nameof(LoginProvider.UserCreatePassword):
                        case nameof(LoginProvider.UserForgotPassword):
                            path = path + "/User/CreatePassword";
                            break;
                    }
                   
                    var uriBuilder = new UriBuilder(path);
                    var query = HttpUtility.ParseQueryString(uriBuilder.Query);
                    
                    query["code"] = code;
                    uriBuilder.Query = query.ToString();

                    var callbackUrl = uriBuilder.Uri.ToString();
                    string cleanedUrl = callbackUrl.Replace("http://", "").Replace("http//", "");
                    callbackUrl = "https://" + cleanedUrl;

                    The_UserTokens? token = await _userTokenRepository.GetTokenByUserIdAndProvider(user.Id, loginProvider);
                    if (token == null)
                    {

                        The_UserTokens _UserTokens = new ()
                        {
                            UserId = user.Id,
                            LoginProvider = loginProvider,
                            Name = DateTimeOffset.Now.UtcDateTime.ToString("yyyyMMddHHmmss") + "_" + loginProvider,
                            Value = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code)),
                            Id = Guid.NewGuid().ToString(),
                            CreatedDate = DateTimeOffset.Now.UtcDateTime,
                            CreatedBy = user.Id,
                            ModifiedDate = DateTimeOffset.Now.UtcDateTime,
                            ModifiedBy = user.Id
                        };
                        await _userTokenRepository.AddAsync(_UserTokens);
                        resent = false;
                    }
                    else
                    {
                        token.ModifiedDate = DateTimeOffset.Now.UtcDateTime;
                        token.DeletedDate = DateTimeOffset.Now.UtcDateTime;
                        //token.ModifiedBy = user.Id;
                        // we need to update deletedate for old token BECAUSE we verify token valid with ModifiedDate and token used with ModifiedDate and ModifiedBy has value
                        await _userTokenRepository.UpdateAsync(token);
                        // after that we create new token

                        The_UserTokens _UserTokens = new ()
                        {
                            UserId = user.Id,
                            LoginProvider = loginProvider,
                            Name = DateTimeOffset.Now.UtcDateTime.ToString("yyyyMMddHHmmss") + "_" + loginProvider,
                            Value = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code)),
                            Id = Guid.NewGuid().ToString(),
                            CreatedDate = DateTimeOffset.Now.UtcDateTime,
                            CreatedBy = user.Id,
                            ModifiedDate = DateTimeOffset.Now.UtcDateTime,
                            ModifiedBy = user.Id
                        };
                        await _userTokenRepository.AddAsync(_UserTokens);

                        resent = true;
                    }

                    BaseResponse response;

                    //switch (parsedProvider)
                    //{
                    //    case LoginProvider.UserVerify:
                    //        response = await _mailBusiness.SendMailVerifyAsync(email, callbackUrl, resent);
                    //        break;

                    //    case LoginProvider.UserCreatePassword:
                    //        response = await _mailBusiness.SendMailNewPasswordAsync(email, callbackUrl);
                    //        break;

                    //    case LoginProvider.UserForgotPassword:
                    //        response = await _mailBusiness.SendMailResetPasswordAsync(email, callbackUrl);
                    //        break;

                    //    default:
                    //        return BadRequestResponse("provider" + Constants.INVALID_DATA);

                    //}

                    //if (response.StatusCode != 200)
                    //{
                    //    return BadRequestResponse(Constants.ERROR_EVENTBUS);
                    //}

                    //transaction.Complete();
                    return SuccessResponse(callbackUrl);
                
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex.InnerException ?? ex);
            }
        }

        /// <summary>
        /// Used : Return go to sign in page 2 type like(Expired); |
        /// Expired : Return Expired page; ( 2 type display and we can get direct type by string replace "_" different Message in Popup: 1. Init Password Expired(LoginProvider.UserCreatePassword), 2. Forgot password Expired(LoginProvider.UserForgotPassword))|
        /// InvalidToken : Return Invalid page; |
        /// verified : verified complete but not created password yet
        /// </summary>
        /// <returns></returns>
        public async Task<BaseResponse> checkUserToken(string Code)
        {
            try
            {
                if (Code is null)
                {
                    return BadRequestResponse($"{Constants.DATA_NULL}");
                }
                var result = await _userTokenRepository.GetTokenByCode(Code);
                // invalid token when token not match in database
                if (result == null)
                {
                    return BadRequestResponse($"InvalidToken");
                }
                var user = await _userRepository.GetByIdAsync(result.UserId);
                // if token match but user created password successfully this func will return Used after thay user can login to system
                if (result != null && result.DeletedDate != null && result.DeletedBy != null && user.PasswordHash != null)
                {
                    if (result.LoginProvider.ToString() == "UserCreatePassword" || result.LoginProvider.ToString() == "UserForgotPassword")
                    {
                        return BadRequestResponse($"Used_" + result.LoginProvider);
                    }
                    else
                    {
                        return BadRequestResponse($"Used");
                    }           
                }
                // if token match but user not created password yet this func will return verified
                if (result != null && result.DeletedDate != null && result.DeletedBy != null)
                {
                    return BadRequestResponse($"verified");
                }
                // if token match but this token used
                if (result != null && result.DeletedDate != null)
                {
                    if(result.LoginProvider.ToString() == "UserCreatePassword" || result.LoginProvider.ToString() == "UserForgotPassword")
                    {
                        return BadRequestResponse($"Expired_" + result.LoginProvider);
                    }
                    else
                    {
                        return BadRequestResponse($"Expired");
                    }
                }
                TokenStateDTO tokenStateDTO = new TokenStateDTO(); 
                tokenStateDTO.UserId = user.Id;
                tokenStateDTO.Provider = result.LoginProvider;
                //success return Obj Data
                return SuccessResponse(tokenStateDTO); 
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex.InnerException ?? ex);
            }

        }
        public async Task<BaseResponse> HandleVerificationCode(string UserId, string Code)
        {
            using (var transaction = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
            {
                try
                {
                    if (UserId is null || Code is null)
                    {
                        return BadRequestResponse($"{Constants.DATA_NULL}");
                    }

                    var token = await _userTokenRepository.GetTokenByCode(Code);


                    var user = await _userRepository.GetByIdAsync(token.UserId);
                    if (user is null)
                    {
                        return NotFoundResponse("UserId" + Constants.NOT_FOUND_DATA);
                    }
                    //verify code

                    var result = await _userTokenRepository.VerifyTokenAsync(user, Code);

                    if (result != null && result.DeletedDate == null)
                    {
                        result.DeletedBy = result.UserId;
                        result.DeletedDate = DateTimeOffset.Now.UtcDateTime;

                        await _userTokenRepository.UpdateAsync(result);

                        user.EmailConfirmed = true;

                        await _userRepository.UpdateAsync(user);

                        transaction.Complete();

                        return SuccessResponse(LoginProvider.UserVerify.ToString(), $"Code{Constants.SUCCESS_VERIFY}");

                    }

                    if (result != null && result.DeletedDate != null)
                    {
                        return BadRequestResponse($"Expire{Constants.NOT_MATCH}");
                    }

                    if (result == null)
                    {
                        return BadRequestResponse($"InvalidToken{Constants.NOT_MATCH}");
                    }

                    throw new InvalidOperationException("Somethings Wrong");
                }
                catch (Exception ex)
                {
                    return CatchErrorResponse(ex.InnerException ?? ex);
                }
            }
        }

        public async Task<BaseResponse> UpdateStatusUserByEmailAsync(string email, bool status)
        {
            try
            {
               var response = await _userRepository.GetUserByEmailAsync(email);
               if (response == null) {
                  
                    return NotFoundResponse("User" + Constants.NOT_FOUND_DATA);
               }
               else
               {
                    The_User userUpdate = response;
                    userUpdate.IsActive = status;
                    if (!status)
                    {
                        // Also set DeletedDate and DeletedBy for tracking when deactivating
                        userUpdate.DeletedDate = DateTime.UtcNow;
                        // DeletedBy can be set by the business layer if needed
                    }
                    else
                    {
                        // Clear DeletedDate and DeletedBy when reactivating
                        userUpdate.DeletedDate = null;
                        userUpdate.DeletedBy = null;
                    }
                    await _userRepository.UpdateAsync(userUpdate);
                    return SuccessResponse("User" + Constants.SUCCESS_UPDATE);
               }
            }
            catch (Exception ex) { 
                return CatchErrorResponse(ex.InnerException ??  ex);
            }
        }

        public async Task<BaseResponse> RegisterUserAsync(AddUserInput input)
        {
            using var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled);
            if (await _userRepository.CheckExistUserNameAsync(input.Username))
                return BadRequestResponse("username" + Constants.DUPLICATE_DATA);

            if (await _userRepository.CheckExistEmailAsync(input.Email))
                return BadRequestResponse("email" + Constants.DUPLICATE_DATA);

            //if (!string.IsNullOrWhiteSpace(input.PhoneNumber))
            //{
            //    if (await _userRepository.CheckExistPhoneNumberAsync(input.PhoneNumber))
            //        return BadRequestResponse("phoneNumber" + Constants.DUPLICATE_DATA);
            //}

            var fullName = $"{input.LastName} {input.FirstName}";

            try
            {
                The_User user = new()
                {
                    Email = input.Email,
                    NormalizedEmail = input.Email.ToUpper(),
                    UserName = fullName,
                    IsActive = true,
                    NormalizedUserName = fullName.ToUpper(),
                    EmailConfirmed = false,
                    SecurityStamp = Guid.NewGuid().ToString().ToUpper(),
                };

                var response = await _userRepository.CreateAsync(user, input.Password);
                if (!response.Succeeded)
                {
                    var errList = new List<string>();
                    foreach (var item in response.Errors)
                    {
                        errList.Add(item.Description);
                    }
                    return DefineResponse((int)HttpStatusCode.BadRequest, "FAILED :: Register failed", errList);
                }

                // set default User role
                var asignRoleResult = await AssignRoleToUser(input.Email, "User");
                if (asignRoleResult.StatusCode == 200)
                {
                    // Send out an email verify to the User
                    var mailResponse = await SendUrlVerify(user.Email, "UserVerify");
                    if (mailResponse.StatusCode != 200)
                    {
                     
                        return BadRequestResponse("user_ERR_SEND_MAIL");

                    }
                    scope.Complete();
                    //var getUser = await _userRepository.GetUserByEmailAsync(input.Email);
                    return mailResponse;
                }

                //return BadRequestResponse(asignRoleResult.Message.ToString() ?? "");
                return BadRequestResponse("user_ERR_ASIGN_ROLE");
                
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex);
            }
        }

        public async Task<BaseResponse> RenewAccessToken(RefreshRequest request)
        {

            if (string.IsNullOrEmpty(request.RefreshToken))
                return BadRequestResponse("Refresh token is required");
            var decodedToken = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(request.RefreshToken));
            var userToken = (await _userTokenRepository
                              .FindAsync(x => x.Value == decodedToken
                                           && x.LoginProvider == LoginProvider.RefreshToken.ToString()))
                              .FirstOrDefault();
            if (userToken == null)
                return BadRequestResponse("Invalid refresh token");

            var jwtSettings = _configuration.GetSection("Jwt");
            int refreshDays = int.Parse(jwtSettings["ExpDayRefeshToken"] ?? "30");

            var refreshExpiry = userToken.CreatedDate?.AddDays(refreshDays);
            if (DateTime.UtcNow > refreshExpiry)
                return BadRequestResponse("Refresh token expired, please login again");
            var user = await _userRepository.GetByIdAsync(userToken.UserId);
            if (user == null)
                return BadRequestResponse("User not found");

            JwtSecurityToken token = await CreateNewJWTtoken(user);
            var tokenJWT = new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token),
                refreshToken = request.RefreshToken,
            };
            return SuccessResponse(tokenJWT);
        }
        public async Task<BaseResponse> LoginAsync(LoginInput input)
        {
            if (!Enum.IsDefined(typeof(AuthTypeEnum), input.AuthType))
                return BadRequestResponse("authType" + Constants.INVALID_DATA);

            var user = new The_User();

            switch (input.AuthType)
            {
                case AuthTypeEnum.Username:
                    {
                        user = await _userRepository.GetUserByUsernameAsync(input.Email);

                        if (user == null)
                            return NotFoundResponse("username" + Constants.NOT_FOUND_DATA);
                    }
                    break;

                case AuthTypeEnum.Email:
                    {
                        user = await _userRepository.GetUserByEmailAsync(input.Email);

                        if (user == null)
                            return NotFoundResponse("email" + Constants.NOT_FOUND_DATA);
                    }
                    break;
            }

            try
            {
                var result = await _userRepository.LoginAsync(new string(user.UserName), new string(input.Password), input.RememberMe, lockoutOnFailure: false);
                if (result.Succeeded)
                {
                    var findUserAccessToken = await _userTokenRepository.FindAsync(x => x.UserId.Equals(user.Id) && x.LoginProvider.Equals(LoginProvider.RefreshToken.ToString()));
                   
                    //Remove all old RefeshToken
                    if(findUserAccessToken != null)
                        await _userTokenRepository.DeleteRangeAsync(findUserAccessToken);

                    // save accessToken to the UserTokens table
                    var refreshToken = await _userRepository.GenerateEmailConfirmationTokenAsync(user);
                    The_UserTokens refreshUserToken = new()
                    {
                        UserId = user.Id,
                        LoginProvider = LoginProvider.RefreshToken.ToString(),
                        Name = DateTimeOffset.Now.UtcDateTime.ToString("yyyyMMddHHmmss") + "_" + LoginProvider.AccessToken.ToString(),
                        Value = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(refreshToken)),
                        Id = Guid.NewGuid().ToString(),
                        CreatedBy = user.Id,
                        CreatedDate = DateTimeOffset.Now.UtcDateTime,
                        ModifiedBy = user.Id,
                        ModifiedDate = DateTimeOffset.Now.UtcDateTime,
                        DeletedBy = user.Id,
                        DeletedDate = DateTimeOffset.Now.UtcDateTime,
                    };
                    await _userTokenRepository.AddAsync(refreshUserToken);
                    JwtSecurityToken token = await CreateNewJWTtoken(user);

                    var tokenJWT = new
                    {
                        token = new JwtSecurityTokenHandler().WriteToken(token),
                        refreshToken = refreshToken,
                    };
                    return SuccessResponse(tokenJWT);
                }
                else if (result.IsLockedOut)
                {
                    return DefineResponse((int)HttpStatusCode.Forbidden, "Error: User account locked out.");
                }
                else
                {
                    //errorMessage = "Error: Invalid login attempt.";
                    return BadRequestResponse("Error: Invalid login attempt.");
                }
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex);
            }
        }
        public async Task<JwtSecurityToken> CreateNewJWTtoken(The_User user)
        {
            var roles = await _userRepository.GetUserRoleAsync(user);
            if (roles == null)
                return null;
            var claims = new List<Claim>
                    {
                        new Claim(JwtRegisteredClaimNames.Sub, user.UserName),
                        new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                        new Claim("UserId", user.Id.ToString()),
                    };

            foreach (var role in roles)
                claims.Add(new Claim(ClaimTypes.Role, role));

            var jwtSettings = _configuration.GetSection("Jwt");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Secret"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            var expires = DateTime.UtcNow.AddMinutes(Convert.ToDouble(jwtSettings["ExpireMinutes"]));

            var token = new JwtSecurityToken(
                issuer: jwtSettings["ValidIssuer"],
                audience: jwtSettings["ValidAudience"],
                claims: claims,
                expires: expires,
                signingCredentials: creds
            );
            return token;
        }

        public async Task<BaseResponse> RenewPasswordAsync(string code, CreatePasswordInput input)
        {
            if (input.Password != input.ConfirmPassword)
                return BadRequestResponse("confirmPassword" + Constants.NOT_MATCH);

            try
            {
                // Because for got password directly go to Create Password page this is reason why need to verify token in this step 
                var token = await _userTokenRepository.GetTokenByCode(code);

                if (token != null && token.DeletedDate != null && token.DeletedBy != null)
                {
                    return BadRequestResponse($"Used");
                }

                if (token != null && token.DeletedDate != null)
                {
                    return BadRequestResponse($"Expired");
                }

                if (token == null)
                {
                    return BadRequestResponse($"InvalidToken");
                }

                The_User user = new The_User();
                if (token.UserId.ToString() == input.UserId.ToString())
                {
                    user = await _userRepository.GetByIdAsync(input.UserId);
                }
                else
                {
                    return BadRequestResponse("UserIDToken" + Constants.NOT_MATCH);
                }

                if (user == null)
                    return NotFoundResponse("user" + Constants.NOT_FOUND_DATA);

                user.ModifiedBy = Guid.Parse(user.Id.ToString());
                user.ModifiedDate = DateTimeOffset.Now.UtcDateTime;
                user.IsActive = true;

                if (token != null && token.DeletedDate == null)
                {
                    token.DeletedBy = token.UserId;
                    token.DeletedDate = DateTimeOffset.Now.UtcDateTime;

                    await _userTokenRepository.UpdateAsync(token);
                }

                var response = await _userRepository.RenewPasswordAsync(user, new string(input.Password));

                if (response.Succeeded)
                {
                    return SuccessResponse(response);
                }
                return BadRequestResponse(response.Errors.ToString());
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex);
            }
        }

        public async Task<BaseResponse> ChangePasswordAsync(ChangePasswordInput input)
        {
            if (input.NewPassword != input.ConfirmPassword)
                return BadRequestResponse("repeatPassword" + Constants.NOT_MATCH);

            try
            {
                var user = await _userRepository.GetByIdAsync(input.UserId);

                if (user == null)
                    return NotFoundResponse("user" + Constants.NOT_FOUND_DATA);

                user.ModifiedBy = Guid.Parse(_currentUser.GetCurrentUserId());
                user.ModifiedDate = DateTimeOffset.Now.UtcDateTime;

                var response = await _userRepository.ChangePasswordAsync(user, new string(input.OldPassword), new string(input.NewPassword));

                return SuccessResponse(response);
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex);
            }
        }

    }
}