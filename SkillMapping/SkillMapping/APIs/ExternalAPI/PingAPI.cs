using SkillMapping.Shared.Utilities;
using NLog;
using System.Reflection;
using System.Security.Claims;

namespace SkillMapping.Endpoints.ExternalAPI
{
    public class PingAPI
    {
        private static Logger _logger = LogManager.GetCurrentClassLogger();

        public PingAPI(WebApplication app)
        {
            var routeBuilder = app.MapGroup($"{Constants.EXTERNAL_API}");

            routeBuilder.MapGet("ping", BasicPing)
               .RequireAuthorization(policy => policy.RequireRole("Admin"));

            // ping with minimal auth (no roles, etc)
            routeBuilder.MapGet("pang", DifferentPing)
                .RequireAuthorization();
        }

        private static IResult DifferentPing(HttpContext context)
        {
            var message = "Different Ping with Auth";
            _logger.Info(message);
            return Results.Ok(message);
        }

        private static async Task<IResult> BasicPing(IConfiguration _config, HttpContext context)
        {
            try
            {
                _logger.Info("Starting Basic Ping with Auth");
                var userId = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                List<string> result = new List<string>();
                Assembly assembly = Assembly.GetEntryAssembly();
                result.Add("Ping: With Added Auth");
                result.Add("=====================");
                result.Add($"User: {userId}");
                result.Add($"Environment: {Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? ""}");
                result.Add($"Machine Name: {Environment.MachineName}");
                result.Add($"OS Version: {Environment.OSVersion.ToString() ?? ""}");
                result.Add($"Name: {assembly.GetName().Name ?? ""}");
                result.Add($"Version: {assembly.GetName().Version.ToString() ?? ""}");
                result.Add($".Net Framework: {AppDomain.CurrentDomain.SetupInformation.TargetFrameworkName ?? ""}");


                return Results.Ok(result);

            }
            catch (Exception ex)
            {
                _logger.Error("Failed Basic Ping with Auth {ex}", ex);
                return Results.BadRequest(ex.Message);
            }
        }

    }
}
