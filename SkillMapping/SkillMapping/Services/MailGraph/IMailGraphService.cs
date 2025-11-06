using Microsoft.Graph;

namespace SkillMapping.Services.MailGraph
{
    public interface IMailGraphService
    {
        public Task<GraphServiceClient> GetExchangeServiceAsync(string from);
        public string FillTemplate(string template, Dictionary<string, string> values);
        public Task SendEmailAsync(GraphServiceClient service, string recipient, string subject, string template, Dictionary<string, string> values,
            List<string> ccRecipients = null,
            Dictionary<string, string> additionalHeaders = null);
        public Task SendEmaiForManyUserlAsync(GraphServiceClient service, List<string> recipient, string subject, string template, Dictionary<string, string> values,
         List<string> ccRecipients = null,
         Dictionary<string, string> additionalHeaders = null);
        public Task SendEmailWithAttachmentAsync(GraphServiceClient service, string recipient, string subject, string template, Dictionary<string, string> values,
            string attachmentPath, List<string> ccRecipients = null,
            Dictionary<string, string> additionalHeaders = null);

    }
}
