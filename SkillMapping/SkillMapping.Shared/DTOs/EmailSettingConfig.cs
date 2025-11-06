using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SkillMapping.Shared.DTOs
{
    public class EmailSettingConfig
    {
        public string Sender { get; set; }
        public string ContactUsTo { get; set; }
        public string EmploymentTo { get; set; }
        public string BrochureDownloadFormTo { get; set; }
        public List<string> TechnicalMemberMail { get; set; }
        public List<string> ccRecipientsDef { get; set; }
        public List<string> ccRecipientsContactUs { get; set; }
        public List<string> ccRecipientsCareers { get; set; }
        public List<string> ccRecipientsWhitepaper { get; set; }
    }
}
