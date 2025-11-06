using SkillMapping.Shared.Utilities;
using NLog;

namespace SkillMapping.APIs.ExternalAPI
{
    public class NoAuthAPI
    {
        private static Logger _logger = LogManager.GetCurrentClassLogger();

        public NoAuthAPI(WebApplication app)
        {
            var routeBuilder = app.MapGroup($"{Constants.EXTERNAL_API}/noauth");

            routeBuilder.MapGet("pong", NoAuthPing)
                .AllowAnonymous();
        }

        private static async Task<IResult> NoAuthPing()
        {
            try
            {
                List<string> result = new List<string>();
                result.Add("Ping: No Auth");
                result.Add("=============");
                result.Add($"Environment: {Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? ""}");
                result.Add($"Machine Name: {Environment.MachineName}");
                result.Add($"OS Version: {Environment.OSVersion.ToString() ?? ""}");
                _logger.Info("Ping: No Auth");
                _logger.Warn("Ping: No Auth");
                _logger.Error("Ping: No Auth");
                return Results.Ok(result);
            }
            catch (Exception ex)
            {
                _logger.Error("Failed NoAuth Ping {ex}", ex);
                return Results.BadRequest(ex.Message);
            }
        }
    }
}
