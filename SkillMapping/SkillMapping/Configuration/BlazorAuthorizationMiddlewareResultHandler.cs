using SkillMapping.Shared.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Policy;
using Newtonsoft.Json;

namespace SkillMapping.Configuration;
public class BlazorAuthorizationMiddlewareResultHandler : IAuthorizationMiddlewareResultHandler
{
    public async Task HandleAsync(RequestDelegate next, HttpContext context, AuthorizationPolicy policy, PolicyAuthorizationResult authorizeResult)
    {
        if (!context.Response.HasStarted)
        {
            if (authorizeResult.Forbidden)
            {
                // Log, set status code, and write response if the response hasn't started
                var endpoint = context.GetEndpoint();
                if (endpoint is not null && endpoint.Metadata.Any(md => md.GetType() == typeof(ApiAuthorizeAttribute)))
                {
                    context.Response.ContentType = "application/json";

                    var user = context.User;
                    var getMetaData = endpoint.Metadata.GetMetadata<ApiAuthorizeAttribute>();
                    // Check if the user has the required role
                    if (getMetaData != null && getMetaData.Roles != null && !user.IsInRole(getMetaData.Roles))
                    {
                        await HttpJsonResponseAsync(context, "Access Forbidden", StatusCodes.Status403Forbidden);
                        return;
                    }
                }

                var message = "Access Denied: You do not have the necessary permissions to access this resource.";
                await context.Response.WriteAsync(message);
                return; // Important to return after handling the response to prevent further processing
            }

            if (authorizeResult.Challenged)
            {
              
                var endpoint = context.GetEndpoint();

                if (endpoint is not null && endpoint.Metadata.Any(md => md.GetType() == typeof(ApiAuthorizeAttribute)))
                {
                   
                    // Validate authentication for API
                    context.Response.ContentType = "application/json";

                    var user = context.User;
                    // Check if the user is authenticated
                    if (!user.Identity?.IsAuthenticated ?? false)
                    {
                        await HttpJsonResponseAsync(context, "Unauthorized access", StatusCodes.Status401Unauthorized);
                        return;
                    }

                    var getMetaData = endpoint.Metadata.GetMetadata<ApiAuthorizeAttribute>();
                    // Check if the user has the required role
                    if (getMetaData != null && getMetaData.Roles != null && !user.IsInRole(getMetaData.Roles))
                    {
                        await HttpJsonResponseAsync(context, "Access Forbidden", StatusCodes.Status403Forbidden);
                        return;
                    }
                }
                else
                {
                    // Normally redirect to login page
                    context.Response.StatusCode = StatusCodes.Status302Found; // HTTP 302 for redirection
                    context.Response.Headers.Location = "/Login"; // Redirect to the login page
                    return; // Prevent further processing after setting the redirect
                }
            }
        }
        if (context.Items.ContainsKey("TokenExpired") && (bool)context.Items["TokenExpired"] == true)
        {
            // Token expired
            await HttpJsonResponseAsync(context, "TokenExpired", StatusCodes.Status401Unauthorized);
            return;
        }
        // If authorization is successful or response has already started, just continue the pipeline
        await next(context);
    }

    private async Task HttpJsonResponseAsync(HttpContext context, string message, int statusCode)
    {
        context.Response.StatusCode = statusCode;
        var response = new BaseResponse() { Message = message, StatusCode = statusCode };
        await context.Response.WriteAsync(JsonConvert.SerializeObject(response));
    }
}
