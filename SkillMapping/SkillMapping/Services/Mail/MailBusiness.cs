using SkillMapping.Dal.Entities;
using SkillMapping.Services.CurrentUsers;
using SkillMapping.Services.MailGraph;
using SkillMapping.Shared.DTOs;
using SkillMapping.Shared.Utilities;
using Microsoft.AspNetCore.Identity;

namespace SkillMapping.Services.Mail
{
    public class MailBusiness : BaseBusiness, IMailBusiness
    {
        private readonly IConfiguration Configuration;
        private readonly IMailGraphService MailGraphService;
        private readonly SignInManager<The_User> SignInManager;
        private readonly IUserStore<The_User> UserStore;
        private readonly UserManager<The_User> UserManager;
        private ILogger<MailBusiness> _logger;
        public MailBusiness(
            IConfiguration configuration,
            IMailGraphService mailGraphService,
            SignInManager<The_User> signInManager,
            IUserStore<The_User> userStore,
            UserManager<The_User> userManager, 
            ICurrentUserBusiness currentUserBusiness,
            ILogger<MailBusiness> logger
        ) : base(currentUserBusiness, logger)
        {
            Configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
            MailGraphService = mailGraphService ?? throw new ArgumentNullException(nameof(mailGraphService));
            SignInManager = signInManager ?? throw new ArgumentNullException(nameof(signInManager));
            UserStore = userStore ?? throw new ArgumentNullException(nameof(userStore));
            UserManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
            _logger = logger;
        }
        public async Task<BaseResponse> SendEmailAsync(string email, string callBackUrl, string templateFileName, string subject, string successMessage)
        {
            // Load email settings
            var getEmailSetting = Configuration.GetSection("EmailSettings").Get<EmailSettingConfig>();
            var sender = getEmailSetting?.Sender;
            List<string>? ccRecipient = null;
            if (getEmailSetting?.ccRecipientsContactUs != null && getEmailSetting?.ccRecipientsContactUs.Count > 0)
            {
                ccRecipient = getEmailSetting?.ccRecipientsContactUs;
            }

            if (sender == null)
            {
                Console.WriteLine("Sender not found");
                return DataNullResponse();
            }

            Console.WriteLine(sender);

            // Load email template
            string templatePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/template/", templateFileName);
            string emailTemplate = GetTemplateFromFile(templatePath);

            // Prepare email values and headers
            var infoOptHeaders = new Dictionary<string, string>
            {
                { "x-InfoHeader", "Reply-to: " + email }
            };

                    var values = new Dictionary<string, string>
            {
                { "email", email },
                { "callBackURL", callBackUrl }
            };

            try
            {
                // Get exchange service
                var exchangeService = await MailGraphService.GetExchangeServiceAsync(sender);

                // Send email
                await MailGraphService.SendEmailAsync(exchangeService, email, subject, emailTemplate, values, ccRecipient, infoOptHeaders);
                
                return SuccessResponse(message: successMessage);
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex);
            }
        }
        public async Task<BaseResponse> SendMailSysErrForTechTeamAsync(string error)
        {
            // Load email settings
            var getEmailSetting = Configuration.GetSection("EmailSettings").Get<EmailSettingConfig>();
            var sender = getEmailSetting?.Sender;
            var technicalMemberMail = getEmailSetting?.TechnicalMemberMail;
            var ccRecipient = getEmailSetting?.ccRecipientsContactUs;

            if (sender == null)
            {
                Console.WriteLine("Sender not found");
                return DataNullResponse();
            }

            Console.WriteLine(sender);

            // Load email template
            string templatePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/template/", "EmailSysErr.html");
            string emailTemplate = GetTemplateFromFile(templatePath);

            // Prepare email values and headers
            var infoOptHeaders = new Dictionary<string, string>
            {
                { "x-InfoHeader", "Reply-to: " + technicalMemberMail }
            };

            var values = new Dictionary<string, string>
            {
           
                { "systemErrorText", error }
            };
            string subject = "Carbondex Lite have system error while processing your request.";
            try
            {
                // Get exchange service
                var exchangeService = await MailGraphService.GetExchangeServiceAsync(sender);

                // Send email
                await MailGraphService.SendEmaiForManyUserlAsync(exchangeService, technicalMemberMail, subject, emailTemplate, values, ccRecipient, infoOptHeaders);

                return SuccessResponse("SEND_MAIL_SUCCESS");
            }
            catch (Exception ex)
            {
                return CatchErrorResponse(ex);
            }
        }
        // Wrapper methods for specific email types
        public Task<BaseResponse> SendMailNewPasswordAsync(string email, string callBackUrl)
        {
            string templateFileName = "EmailNewPassword.html";
            string subject = "Create Your Password to Complete Registration";
            string successMessage = $"EmailTypeNewPassword{Constants.SUCCESS_CREATE}";
            return SendEmailAsync(email, callBackUrl, templateFileName, subject, successMessage);
        }

        public Task<BaseResponse> SendMailResetPasswordAsync(string email, string callBackUrl)
        {
            string templateFileName = "EmailResetPassword.html";
            string subject = "Reset Your Password";
            string successMessage = $"EmailTypeResetPassword{Constants.SUCCESS_CREATE}";
            return SendEmailAsync(email, callBackUrl, templateFileName, subject, successMessage);
        }


        public Task<BaseResponse> SendMailVerifyAsync(string email, string callBackUrl, bool? reSend)
        {
            string templateFileName = "EmailVerifyAccount.html";
            string subject = "Verification Link for your Account";
     
            if (reSend.HasValue && reSend == true)
            {
                subject = "Resent: " + subject;
            }

            string successMessage = $"EmailTypeVerify{Constants.SUCCESS_CREATE}";
            return SendEmailAsync(email, callBackUrl, templateFileName, subject, successMessage);
        }

        private string GetTemplateFromFile(string templateFilePath)
        {
            if (File.Exists(templateFilePath))
            {
                return File.ReadAllText(templateFilePath);
            }
            else
            {
                throw new FileNotFoundException("Template file not found", templateFilePath);
            }
        }
    }
}
