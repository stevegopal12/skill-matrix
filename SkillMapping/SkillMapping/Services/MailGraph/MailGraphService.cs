using Azure.Core;
using Azure.Identity;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using Microsoft.Graph.Users.Item.SendMail;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using System.Net.Http.Headers;
using System.Net.Mail;

namespace SkillMapping.Services.MailGraph
{
    public class CustomAuthenticationProvider : IAuthenticationProvider
    {
        private readonly Func<Task<string>> _getAccessToken;

        public CustomAuthenticationProvider(Func<Task<string>> getAccessToken)
        {
            _getAccessToken = getAccessToken ?? throw new ArgumentNullException(nameof(getAccessToken));
        }

        public async Task AuthenticateRequestAsync(RequestInformation request, Dictionary<string, object> additionalAuthenticationContext, CancellationToken cancellationToken)
        {
            if (request == null)
            {
                throw new ArgumentNullException(nameof(request));
            }

            var accessToken = await _getAccessToken();

            if (string.IsNullOrEmpty(accessToken))
            {
                throw new InvalidOperationException("Access token cannot be null or empty.");
            }

            request.Headers.Add("Authorization", new AuthenticationHeaderValue("Bearer", accessToken).ToString());
        }

    }
    
    public class MailGraphService : IMailGraphService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<MailGraphService> _logger;

        public MailGraphService(IConfiguration configuration, ILogger<MailGraphService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task<GraphServiceClient> GetExchangeServiceAsync(string from)
        {
            _logger.LogInformation("Starting Graph GetExchangeServiceAsync");

            try
            {
                var ewsUrl = _configuration["MicrosoftExchange:EwsUrl"];
                var clientId = _configuration["MicrosoftExchange:ClientId"];
                var clientSecret = _configuration["MicrosoftExchange:ClientSecret"];
                var tenantId = _configuration["MicrosoftExchange:TenantId"];
                string[] scopes = { "https://graph.microsoft.com/.default" }; // Application-level permissions new[] { "https://outlook.office365.com/.default" }

                // using Azure.Identity;
                var options = new ClientSecretCredentialOptions
                {
                    AuthorityHost = AzureAuthorityHosts.AzurePublicCloud,
                };

                _logger.LogInformation($"{ewsUrl} {clientId} {clientSecret} {tenantId} {from}");

                // Create a credential using clientId and clientSecret
                // https://learn.microsoft.com/dotnet/api/azure.identity.clientsecretcredential
                var clientSecretCredential = new ClientSecretCredential(tenantId, clientId, clientSecret, options);

                // Initialize Microsoft Graph client
                var graphClient = new GraphServiceClient(clientSecretCredential);
                try
                {
                    var user = graphClient.Users[from];
                    var me = await user.GetAsync();
                    _logger.LogInformation($"Hello, {me.DisplayName}");
                }
                catch (Exception ex)
                {
                    _logger.LogError($"Error: {ex.Message}");
                }

                return await Task.FromResult(graphClient); // To maintain async signature
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error in GetExchangeServiceAsync: {ex.Message}");
                throw;
            }
        }

        async Task<string> getAccessToken()
        {
            var ewsUrl = _configuration["MicrosoftExchange:EwsUrl"];
            var clientId = _configuration["MicrosoftExchange:ClientId"];
            var clientSecret = _configuration["MicrosoftExchange:ClientSecret"];
            var tenantId = _configuration["MicrosoftExchange:TenantId"];
            string[] scopes = { "https://graph.microsoft.com/.default" }; //
            // using Azure.Identity;
            var options = new ClientSecretCredentialOptions
            {
                AuthorityHost = AzureAuthorityHosts.AzurePublicCloud,
            };

            var clientSecretCredential = new ClientSecretCredential(tenantId, clientId, clientSecret, options);
            var tokenRequestContext = new TokenRequestContext(scopes);
            var token = clientSecretCredential.GetTokenAsync(tokenRequestContext).Result.Token;

            return await Task.FromResult(token);
        }

        public string FillTemplate(string template, Dictionary<string, string> values)
        {
            foreach (var item in values)
            {
                template = template.Replace($"{{{{{item.Key}}}}}", item.Value);
            }
            return template;
        }
        private async Task SendEmailInternalAsync(
            GraphServiceClient service,
            string recipient,
            string subject,
            string body,
            List<string> ccRecipients = null,
            Dictionary<string, string> additionalHeaders = null,
            string attachmentPath = null)
        {
            await SendEmailCoreAsync(service, new List<string> { recipient }, subject, body, ccRecipients, additionalHeaders, attachmentPath);
        }

        private async Task SendEmailManyUserInternalAsync(
            GraphServiceClient service,
            List<string> recipient,
            string subject,
            string body,
            List<string> ccRecipients = null,
            Dictionary<string, string> additionalHeaders = null,
            string attachmentPath = null)
        {
            await SendEmailCoreAsync(service, recipient , subject, body, ccRecipients, additionalHeaders, attachmentPath);
        }
        private async Task SendEmailCoreAsync(
            GraphServiceClient service,
            List<string> recipient,
            string subject,
            string body,
            List<string> ccRecipients = null,
            Dictionary<string, string> additionalHeaders = null,
            string attachmentPath = null)
        {
            // Create an email message
            var email = new Message
            {
                From = new Recipient
                {
                    EmailAddress = new EmailAddress
                    {
                        Address = "noreply@skillmapping.com"
                    }
                },
                Subject = subject,
                Body = new ItemBody
                {
                    ContentType = BodyType.Html,
                    Content = body
                },
                ToRecipients = recipient.Select(r => new Recipient
                {
                    EmailAddress = new EmailAddress { Address = r }
                }).ToList()
            };

            if (ccRecipients != null)
            {
                email.CcRecipients = new List<Recipient>();
                foreach (var cc in ccRecipients)
                {
                    email.CcRecipients.Add(new Recipient
                    {
                        EmailAddress = new EmailAddress
                        {
                            Address = cc
                        }
                    });
                }
            }

            if (additionalHeaders != null)
            {
                email.InternetMessageHeaders = new List<InternetMessageHeader>();
                foreach (var header in additionalHeaders)
                {
                    email.InternetMessageHeaders.Add(new InternetMessageHeader
                    {
                        Name = header.Key,
                        Value = header.Value
                    });
                }
            }

            if (!string.IsNullOrEmpty(attachmentPath) && File.Exists(attachmentPath))
            {
                email.Attachments.Add(new FileAttachment
                {
                    Name = Path.GetFileName(attachmentPath),
                    ContentBytes = File.ReadAllBytes(attachmentPath)
                });
            }
            else if (!string.IsNullOrEmpty(attachmentPath))
            {
                _logger.LogWarning($"Attachment file not found: {attachmentPath}");
                return;
            }

            try
            {
                var sendMailBody = new SendMailPostRequestBody()
                {
                    Message = email,
                };
                // Send the email
                await service.Users["noreply@skillmapping.com"].SendMail.PostAsync(sendMailBody);
                _logger.LogInformation("Email sent");
            }
            catch (Exception ex)
            {
                _logger.LogError($"ErrorMailGraph SendEmailInternalAsync: {ex.Message}");
                _logger.LogError($"{ex}");
                throw;
            }

            await Task.CompletedTask; // To maintain async signature
        }

        public async Task SendEmailAsync(
            GraphServiceClient service,
            string recipient,
            string subject,
            string template,
            Dictionary<string, string> values,
            List<string> ccRecipients = null,
            Dictionary<string, string> additionalHeaders = null)
        {
            _logger.LogInformation("Starting SendEmailAsync");

            string body = FillTemplate(template, values);
            await SendEmailInternalAsync(service, recipient, subject, body, ccRecipients, additionalHeaders);
        }

        public async Task SendEmailWithAttachmentAsync(
            GraphServiceClient service,
            string recipient,
            string subject,
            string template,
            Dictionary<string, string> values,
            string attachmentPath,
            List<string> ccRecipients = null,
            Dictionary<string, string> additionalHeaders = null)
        {
            _logger.LogInformation("Starting SendEmailWithAttachmentAsync");

            string body = FillTemplate(template, values);
            await SendEmailInternalAsync(service, recipient, subject, body, ccRecipients, additionalHeaders, attachmentPath);
        }

        public async Task SendEmaiForManyUserlAsync(GraphServiceClient service, 
            List<string> recipient,
            string subject,
            string template,
            Dictionary<string, string> values,
            List<string> ccRecipients = null,
            Dictionary<string, string> additionalHeaders = null)
        {
            _logger.LogInformation("Starting SendEmaiForManyUserlAsync");

            string body = FillTemplate(template, values);
            await SendEmailManyUserInternalAsync(service, recipient, subject, body, ccRecipients, additionalHeaders);
        }
    }
}
