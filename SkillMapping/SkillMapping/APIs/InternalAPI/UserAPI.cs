using SkillMapping.Shared.DTOs;
using Microsoft.AspNetCore.Mvc;
using SkillMapping.Shared.Utilities;
using SkillMapping.Shared.DTOs.Paging;
using SkillMapping.Configuration;
using SkillMapping.Services.User;
using SkillMapping.Shared.DTOs.Users;

namespace SkillMapping.APIs.InternalAPI
{
    public class UserAPI
    {
        public UserAPI(WebApplication app)
        {

            var routeBuilder = app.MapGroup($"{Constants.INTERNAL_API}/user");
                //.WithMetadata(new ApiAuthorizeAttribute());

            // Define the routes for Profile API
            routeBuilder.MapGet("/user/{userId}", GetUser);
         
            routeBuilder.MapGet("/paging", GetAllPagingProfiles);
            // AUTHEN ENDPOINT
            routeBuilder.MapGet("", GetUserByEmail);

            routeBuilder.MapGet("/CreatePasswordTokenWithoutSendMail", CreatePasswordTokenWithoutSendMail);

            routeBuilder.MapPost("/renewPassword", RenewPasswordAync);

            routeBuilder.MapPost("/login", LoginAsync);
            routeBuilder.MapPost("/register", Register);
            routeBuilder.MapPost("/refreshToken", RefeshToken);
        }
        private static async Task<BaseResponse> RefeshToken(RefreshRequest refreshRequest, [FromServices] IUserBusiness userBusiness)
        {
            var response = await userBusiness.RenewAccessToken(refreshRequest);
            return response;
        }
        private static async Task<BaseResponse> Register(AddUserInput userInput, [FromServices] IUserBusiness userBusiness)
        {
            var response = await userBusiness.RegisterUserAsync(userInput);
            return response;
        }
        private static async Task<BaseResponse> GetUserByEmail(string email, [FromServices] IUserBusiness userBusiness)
        {
            var response = await userBusiness.GetUserByEmailAsync(email);
            return response;
        }
        // this apli handle create Password token without send mail
        private static async Task<BaseResponse> CreatePasswordTokenWithoutSendMail(Guid userId, [FromServices] IUserBusiness userBusiness)
        {
            //provider : Type enum LoginProvider.UserCreatePassword => Token Type Determination Attribute 
            var response = await userBusiness.CreatePasswordTokenWithoutSendMail(userId);
            return response;
        }

        private static async Task<BaseResponse> RenewPasswordAync([FromQuery] string code, CreatePasswordInput input, [FromServices] IUserBusiness userBusiness)
        {
            var response = await userBusiness.RenewPasswordAsync(code, input);
            return response;
        }

        private static async Task<BaseResponse> LoginAsync(LoginInput input, [FromServices] IUserBusiness userBusiness)
        {
            var response = await userBusiness.LoginAsync(input);
            return response;
        }

        private static async Task<BaseResponse> GetAllPagingProfiles(
                          [FromServices] IUserBusiness userBusiness,
                          [FromQuery] string? search = null,
                          [FromQuery] int pageNumber = 1,
                          [FromQuery] int pageSize = 10)
        {
            var pageParameters = new PageParameters
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                Search = string.IsNullOrWhiteSpace(search) ? null : search
            };

            var response = await userBusiness.GetAllPagingAsync(pageParameters);
            return response;
        }
        private static async Task<BaseResponse> GetUser(Guid userId, [FromServices] IUserBusiness userBusiness)
        {
            var response = await userBusiness.GetRoleByUserId(userId.ToString());
            return response;
        }

    }
}
