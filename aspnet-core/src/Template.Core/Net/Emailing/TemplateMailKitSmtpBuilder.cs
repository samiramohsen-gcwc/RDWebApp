using App.MailKit;
using App.Net.Mail.Smtp;
using MailKit.Net.Smtp;

namespace Template.Net.Emailing
{
    public class TemplateMailKitSmtpBuilder : DefaultMailKitSmtpBuilder
    {
        public TemplateMailKitSmtpBuilder(
            ISmtpEmailSenderConfiguration smtpEmailSenderConfiguration,
            IAppMailKitConfiguration appMailKitConfiguration) : base(smtpEmailSenderConfiguration, appMailKitConfiguration)
        {

        }

        protected override void ConfigureClient(SmtpClient client)
        {
            client.ServerCertificateValidationCallback = (sender, certificate, chain, errors) => true;
            base.ConfigureClient(client);
        }
    }
}
