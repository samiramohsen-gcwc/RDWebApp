using App.Configuration;
using App.Net.Mail;
using App.Net.Mail.Smtp;
using App.Runtime.Security;

namespace Template.Net.Emailing
{
    public class TemplateSmtpEmailSenderConfiguration : SmtpEmailSenderConfiguration
    {
        public TemplateSmtpEmailSenderConfiguration(ISettingManager settingManager) : base(settingManager)
        {

        }

        public override string Password => SimpleStringCipher.Instance.Decrypt(GetNotEmptySettingValue(EmailSettingNames.Smtp.Password));
    }
}